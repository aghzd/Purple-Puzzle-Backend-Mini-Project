using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;

namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutService;
        private readonly ITeamService _teamService;
        private readonly IOurPartnerService  _ourPartner;
        public AboutController(IAboutService aboutService,
                               ITeamService teamService,
                               IOurPartnerService ourPartner)
        {
            _aboutService = aboutService;
            _teamService = teamService;
            _ourPartner = ourPartner;
        }
        public async Task<IActionResult> Index()
        {
            var aboutUs = await _aboutService.GetAllUIAsync();
            var teams = await _teamService.GetAllUIAsync();
            var ourPartners = await _ourPartner.GetAllUIAsync();
            var model = new AboutVM
            {
                AboutUs = aboutUs,
                Teams = teams,
                OurPartners=ourPartners
            };
            return View(model);
        }
    }
}
