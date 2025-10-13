using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.About;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.OurPartner;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Team;

namespace Purple_Puzzle_Backend_Mini_Project.ViewModels
{
    public class AboutVM
    {
        public IEnumerable<AboutUsUIVM> AboutUs { get; set; }
        public IEnumerable<TeamUIVM> Teams { get; set; }
        public IEnumerable<OurPartnerUIVM> OurPartners { get; set; }
    }
}