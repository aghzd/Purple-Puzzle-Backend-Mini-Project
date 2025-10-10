using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SliderVM>> GetAllAsync()
        {
            return await _context.Sliders.Select(s=> new SliderVM
            {
                Id = s.Id,
                Description = s.Description,
                Title = s.Title
            }).ToListAsync();
        }

        public async Task<SliderImage> GetSliderImagesAsync()
        {
           return await _context.SliderImages.FirstOrDefaultAsync();
        }
    }
}
