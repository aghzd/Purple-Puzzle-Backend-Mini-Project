using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class WorkService : IWorkService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public WorkService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task CreateAsync(WorkCreateVM request)
        {
            List<WorkImage> workImages = new();

            foreach (var item in request.Images)
            {
                string fileName = Guid.NewGuid().ToString() + "_" + item.FileName;
                string filePath = Path.Combine(_env.WebRootPath, "assets", "img");

                using FileStream stream = new(filePath, FileMode.Create);   
                await item.CopyToAsync(stream);

                workImages.Add(new WorkImage
                {
                    Name = fileName
                });

            }
            workImages.FirstOrDefault().IsMain = true;

            var work = new Work
            {
                Title = request.Title,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                WorkImages = workImages
            };
            await _context.Works.AddAsync(work);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<WorkUIVM>> GetAllAsync(int? take = null)
        {
            var works = await _context.Works.Include(w=>w.Category).Include(w => w.WorkImages).ToListAsync();
           
            var allWorks = works.Select(w => new WorkUIVM
            {
                Id = w.Id,
                Title = w.Title,
                CardText = w.CardText,
                ClassCategory = w.ClassCategory,
                CategoryName = w.Category.Name,
                Description= w.Description,
                Price = w.Price,
                MainImage = w.WorkImages.Where(w=>w.IsMain).FirstOrDefault().Name
            });
            if (take is null)
                return allWorks;
            return allWorks.Take(take.Value);
        }

        public async Task<IEnumerable<RecentWorkVM>> GetAllRecentAsync(int? take = null)
        {
            var works = await _context.Works.ToListAsync();

            var recentWorks = works.Select(w => new RecentWorkVM
            {
                Id = w.Id,
                Title = w.Title,
                CardText = w.CardText,
                IsRecentImage = w.WorkImages.Where(w=>w.IsRecent).FirstOrDefault().Name
            });
            if (take is null)
                return recentWorks;
            return recentWorks.OrderByDescending(w => w.Id).Take(take.Value);
        }

        public async Task<IEnumerable<WorkVM>> GetAllWorksAsync()
        {
           var works = await _context.Works.Include(w => w.Category)
                                     .Include(w => w.WorkImages)
                                     .Select(w => new WorkVM
           {
               Id = w.Id,
               Title = w.Title,
               Description = w.Description,
               Price = w.Price,
               CategoryName = w.Category.Name,
               MainImage = w.WorkImages.Where(w => w.IsMain).FirstOrDefault().Name
           }).ToListAsync();
            return works;
        }

        public async Task<Work> GetByIdAsync(int id)
        {
            return await _context.Works.Include(w=>w.Category)
                .Include(w=>w.WorkImages).FirstOrDefaultAsync(w => w.Id == id);
        }
    }
}