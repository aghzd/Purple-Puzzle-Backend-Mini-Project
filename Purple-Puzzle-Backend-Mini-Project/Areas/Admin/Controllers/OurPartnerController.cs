using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.OurPartner;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OurPartnerController : Controller
    {
        private readonly IOurPartnerService _partnerService;
        public OurPartnerController(IOurPartnerService ourPartnerService)
        {
            _partnerService = ourPartnerService;
        }
        public async Task<IActionResult> Index()
        {
            var ourPartners = await _partnerService.GetAllAsync();
            if (ourPartners == null) return NotFound();
            return View(ourPartners);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OurPartnerCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            await _partnerService.CreateAsync(request);
            return RedirectToAction(nameof(Index));
        }
    }
}