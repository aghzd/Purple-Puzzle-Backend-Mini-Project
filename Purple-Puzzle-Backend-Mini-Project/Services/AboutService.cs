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
        public AboutService(AppDbContext context)
        {
            _context = context;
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