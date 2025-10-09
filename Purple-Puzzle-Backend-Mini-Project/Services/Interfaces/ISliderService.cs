using Purple_Puzzle_Backend_Mini_Project.Models;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface ISliderService
    {
        public Task<IEnumerable<Slider>> GetAllAsync();
        public Task<SliderImage> GetSliderImages(); 
    }
}