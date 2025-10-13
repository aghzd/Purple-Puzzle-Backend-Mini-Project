using Purple_Puzzle_Backend_Mini_Project.ViewModels.Team;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface ITeamService
    {
        Task<IEnumerable<TeamUIVM>> GetAllUIAsync();
    }
}