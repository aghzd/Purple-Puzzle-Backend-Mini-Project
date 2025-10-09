using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Slider>> GetAllAsync()
        {
            return await _context.Sliders.ToListAsync();
        }

        public async Task<SliderImage> GetSliderImages()
        {
           return await _context.SliderImages.FirstOrDefaultAsync();
        }
    }
}
