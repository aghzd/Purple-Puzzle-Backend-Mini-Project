using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class WorkAdminController : Controller
    {
        private readonly IWorkService _workService;
        private readonly ICategoryService _categoryService;

        public WorkAdminController(IWorkService workService, ICategoryService categoryService)
        {
            _workService = workService;
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var works = await _workService.GetAllWorksAsync();
            if (works == null) return NotFound();
            return View(works);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllUIAsync();
            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllUIAsync();
                ViewBag.Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();
                return View(request);
            }

            foreach (var item in request.Images)
            {
                if (!item.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("UploadImages", "File type must be image");
                    return View();
                }
            }
            
            await _workService.CreateAsync(request);

            return RedirectToAction(nameof(Index));
        }
    }
}