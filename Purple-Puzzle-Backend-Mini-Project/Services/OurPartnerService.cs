using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Models;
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

        public async Task CreateAsync(OurPartnerCreateVM request)
        {
            await _context.OurPartners.AddAsync(new OurPartner
            {
                IconName = request.IconName
            });
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<OurPartnerVM>> GetAllAsync()
        {
            return await _context.OurPartners.Select(o => new OurPartnerVM
            {
                Id = o.Id,
                IconName = o.IconName
            }).ToListAsync();
        }

        public async Task<IEnumerable<OurPartnerUIVM>> GetAllUIAsync()
        {
            return await _context.OurPartners.Select(o => new OurPartnerUIVM
            {
                IconName = o.IconName
            }).ToListAsync();
        }
        public async Task DeleteAsync(OurPartner ourPartner)
        {
             _context.OurPartners.Remove(ourPartner);
            await _context.SaveChangesAsync();
        }
        public async Task<OurPartner> GetByIdAsync(int id)
        {
            return await _context.OurPartners.FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task EditAsync(OurPartner ourPartner, OurPartnerEditVM request)
        {
            ourPartner.IconName = request.IconName;
            await _context.SaveChangesAsync();
        }
    }
}
