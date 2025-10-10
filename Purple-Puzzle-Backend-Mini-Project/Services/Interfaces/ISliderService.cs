using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface ISliderService
    {
        public Task<IEnumerable<SliderVM>> GetAllAsync();
        public Task<SliderImage> GetSliderImagesAsync(); 
    }
}