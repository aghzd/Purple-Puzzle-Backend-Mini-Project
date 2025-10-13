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
        private readonly IWebHostEnvironment _env;
        public SliderService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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

        public async Task EditImageAsync(SliderImage sliderImage, SliderImageEditVM request)
        {
            string oldImageFileName = sliderImage.Image;

            if (request.EditImage != null && request.EditImage.Length > 0)
            {
             
                string originalFileName = Path.GetFileName(request.EditImage.FileName);
                string fileName = Guid.NewGuid() + "_" + originalFileName;

                string folderPath = Path.Combine(_env.WebRootPath, "assets", "img");

                
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, fileName);

                using FileStream stream = new(filePath, FileMode.Create);
                await request.EditImage.CopyToAsync(stream);

                
                sliderImage.Image = fileName;

                
                if (!string.IsNullOrEmpty(oldImageFileName))
                {
                    string oldPath = Path.Combine(folderPath, oldImageFileName);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
            }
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

        public async Task<SliderImage> GetImageByIdAsync(int id)
        {
            return await _context.SliderImages.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<SliderImageVM>> GetSliderImagesAsync()
        {
            return await _context.SliderImages.Select(s => new SliderImageVM
            {
                Id = s.Id,
                Image = s.Image
            }).ToListAsync();
        }
    }
}
