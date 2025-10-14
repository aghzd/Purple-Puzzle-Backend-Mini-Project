using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.About;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class AboutService:IAboutService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public AboutService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        public async Task CreateAsync(AboutUsCreateVM request)
        {
            string fileExtension = Path.GetExtension(request.Image.FileName);
            string fileName = Guid.NewGuid().ToString() + fileExtension;
            string filePath = Path.Combine(_env.WebRootPath, "assets", "img", fileName);

            using (FileStream stream = new(filePath, FileMode.Create))
            {
                await request.Image.CopyToAsync(stream);
            }

            var about = new AboutUs
            {
                Description = request.Description,
                Image = fileName
            };

            await _context.AboutUs.AddAsync(about);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AboutUsVM>> GetAllAsync()
        {
            return await _context.AboutUs.Select(a => new AboutUsVM
            {
                Id = a.Id,
                Description = a.Description,
                Image = a.Image
            }).ToListAsync();
        }

        public async Task<IEnumerable<AboutUsUIVM>> GetAllUIAsync()
        {
            return await _context.AboutUs.Select(a => new AboutUsUIVM
            {
                Description = a.Description,
                Image = a.Image
            }).ToListAsync();
        }

        public async Task<AboutUs> GetByIdAsync(int id)
        {
            return await _context.AboutUs.FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}