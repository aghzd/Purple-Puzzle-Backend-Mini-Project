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

        public async Task CreateAsync(SliderCreateVM request)
        {
            await _context.Sliders.AddAsync( new Slider
            {
                Title = request.Title,
                Description = request.Description,
                IsActive = request.IsActive
            });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Slider slider)
        {
             _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();      
        }

        public async Task EditAsync(Slider slider, SliderEditVM request)
        {
            slider.Title = request.Title;
            slider.Description = request.Description;
            slider.IsActive = request.IsActive;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SliderVM>> GetAllAsync()
        {
            return await _context.Sliders.OrderBy(s=>s.Id).Select(s=> new SliderVM
            {
                Id = s.Id,
                Description = s.Description,
                Title = s.Title,
                IsActive = s.IsActive
            }).ToListAsync();
        }

        public async Task<Slider> GetByIdAsync(int id)
        {
            return await _context.Sliders.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<SliderImage> GetSliderImagesAsync()
        {
           return await _context.SliderImages.FirstOrDefaultAsync();
        }
    }
}
