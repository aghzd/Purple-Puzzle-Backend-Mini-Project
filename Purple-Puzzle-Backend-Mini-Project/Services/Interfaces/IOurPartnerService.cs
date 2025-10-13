using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.OurPartner;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface IOurPartnerService
    {
        Task<IEnumerable<OurPartnerUIVM>> GetAllUIAsync();
        Task<IEnumerable<OurPartnerVM>> GetAllAsync();
        Task<OurPartner> GetByIdAsync(int id);
        public Task DeleteAsync(OurPartner ourPartner);
        public Task CreateAsync(OurPartnerCreateVM request);
        public Task EditAsync(OurPartner ourPartner, OurPartnerEditVM request);
    }
}
