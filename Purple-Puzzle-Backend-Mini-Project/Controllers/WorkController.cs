using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;

namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class WorkController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IWorkService _workService;

        public WorkController(ICategoryService categoryService, IWorkService workService)
        {
            _categoryService = categoryService;
            _workService = workService;
        }
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllUIAsync();
            var works = await _workService.GetAllAsync();
            var model = new OurWorkVM
            {
                Categories = categories,
                Works = works,
            };
            return View(model);
        }
    }
}
