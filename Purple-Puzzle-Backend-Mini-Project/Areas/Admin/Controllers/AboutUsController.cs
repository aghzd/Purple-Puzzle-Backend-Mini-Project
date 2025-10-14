using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.About;

namespace Purple_Puzzle_Backend_Mini_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AboutUsController : Controller
    {
        private readonly IAboutService _aboutService;
        public AboutUsController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }
        public async Task<IActionResult> Index()
        {
            var aboutUs = await _aboutService.GetAllAsync();
            return View(aboutUs);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AboutUsCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            await _aboutService.CreateAsync(request);
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var aboutUs = await _aboutService.GetByIdAsync(id);
            if (aboutUs == null) return NotFound();
            return View(aboutUs);
        }
    }
}