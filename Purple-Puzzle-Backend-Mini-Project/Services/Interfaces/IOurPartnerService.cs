using Purple_Puzzle_Backend_Mini_Project.ViewModels.OurPartner;

namespace Purple_Puzzle_Backend_Mini_Project.Services.Interfaces
{
    public interface IOurPartnerService
    {
        Task<IEnumerable<OurPartnerUIVM>> GetAllUIAsync();
    }
}
