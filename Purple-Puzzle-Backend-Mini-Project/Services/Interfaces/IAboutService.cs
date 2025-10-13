using Purple_Puzzle_Backend_Mini_Project.ViewModels.About;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface IAboutService
    {
         Task<IEnumerable<AboutUsUIVM>> GetAllUIAsync();
    }
}