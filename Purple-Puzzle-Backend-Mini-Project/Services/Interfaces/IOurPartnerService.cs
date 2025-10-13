using Purple_Puzzle_Backend_Mini_Project.ViewModels.OurPartner;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface IOurPartnerService
    {
        Task<IEnumerable<OurPartnerUIVM>> GetAllUIAsync();
        Task<IEnumerable<OurPartnerVM>> GetAllAsync();
        public Task CreateAsync(OurPartnerCreateVM request);
    }
}
