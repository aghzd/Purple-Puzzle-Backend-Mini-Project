using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.OurPartner;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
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

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var ourPartner = await _partnerService.GetByIdAsync(id);
            if (ourPartner == null) return NotFound();
            await _partnerService.DeleteAsync(ourPartner);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var ourPartner = await _partnerService.GetByIdAsync(id);
            if (ourPartner == null) return NotFound();
            return View(ourPartner);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ourPartner = await _partnerService.GetByIdAsync(id);
            if (ourPartner == null) return NotFound();
            var model = new OurPartnerEditVM
            {
                IconName = ourPartner.IconName
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OurPartnerEditVM request)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var ourPartner = await _partnerService.GetByIdAsync(id);
            if (ourPartner == null) return NotFound();
            await _partnerService.EditAsync(ourPartner, request);
            return RedirectToAction(nameof(Index));
        }
    }
}