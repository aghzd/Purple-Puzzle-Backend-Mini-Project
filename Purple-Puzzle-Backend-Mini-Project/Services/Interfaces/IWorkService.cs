using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface IWorkService
    {
        Task<IEnumerable<WorkUIVM>> GetAllAsync(int? take = null);
        Task<IEnumerable<RecentWorkVM>> GetAllRecentAsync(int? take = null);
        public Task<Work> GetByIdAsync(int id);
    }
}
