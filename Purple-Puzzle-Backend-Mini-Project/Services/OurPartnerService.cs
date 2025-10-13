using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.OurPartner;

namespace Purple_Puzzle_Backend_Mini_Project.Services
{
    public class OurPartnerService : IOurPartnerService
    {
        private readonly AppDbContext _context;
        public OurPartnerService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<OurPartnerUIVM>> GetAllUIAsync()
        {
            return await _context.OurPartners.Select(o => new OurPartnerUIVM
            {
                IconName = o.IconName
            }).ToListAsync();
        }
    }
}
