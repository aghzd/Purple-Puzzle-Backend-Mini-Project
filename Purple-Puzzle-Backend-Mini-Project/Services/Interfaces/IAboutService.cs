using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.About;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface IAboutService
    {
         Task<IEnumerable<AboutUsUIVM>> GetAllUIAsync();
        Task<IEnumerable<AboutUsVM>> GetAllAsync();
        Task<AboutUs> GetByIdAsync(int id);
        public Task CreateAsync(AboutUsCreateVM request);
    }
}