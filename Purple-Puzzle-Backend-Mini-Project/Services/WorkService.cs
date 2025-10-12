using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class WorkService : IWorkService
    {
        private readonly AppDbContext _context;
        public WorkService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<WorkUIVM>> GetAllAsync()
        {
            var works = await _context.Works.Include(w=>w.Category).Include(w => w.WorkImages).ToListAsync();
            return  works.Select(w => new WorkUIVM
            {
                Id = w.Id,
                CardText = w.CardText,
                ClassCategory = w.ClassCategory,
                CategoryName = w.Category.Name,
                MainImage = w.WorkImages.Where(w=>w.IsMain).FirstOrDefault().Name
            });
        }
    }
}