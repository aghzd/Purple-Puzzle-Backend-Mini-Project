using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Category;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<CategoryUIVM>> GetAllUIAsync()
        {
            return await _context.Categories.Select(c => new CategoryUIVM
            {
                Id = c.Id,
                Name = c.Name,
                DataFilter = c.DataFilter
            }).ToListAsync();
        }
    }
}
