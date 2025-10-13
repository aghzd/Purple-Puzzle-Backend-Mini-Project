using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Team;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class TeamService : ITeamService
    {
        private readonly AppDbContext _context;
        public TeamService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<TeamUIVM>> GetAllUIAsync()
        {
            return await _context.Teams.Select(t => new TeamUIVM
            {
                Name = t.Name,
                Job = t.Job,
                Image = t.Image
            }).ToListAsync();
        }
    }
}