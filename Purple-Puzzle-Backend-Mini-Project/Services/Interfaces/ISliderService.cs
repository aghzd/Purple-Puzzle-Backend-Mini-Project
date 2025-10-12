using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface ISliderService
    {
        public Task<IEnumerable<SliderVM>> GetAllAsync();
        public Task<Slider> GetByIdAsync(int id);
        public Task<SliderImage> GetImageByIdAsync(int id);
        public Task<IEnumerable<SliderImageVM>> GetSliderImagesAsync(); 
        public Task CreateAsync(SliderCreateVM request);
        public Task DeleteAsync(Slider slider);
        public Task EditAsync(Slider slider,SliderEditVM request);
        public Task EditImageAsync(SliderImage sliderImage, SliderImageEditVM request);
    }
}