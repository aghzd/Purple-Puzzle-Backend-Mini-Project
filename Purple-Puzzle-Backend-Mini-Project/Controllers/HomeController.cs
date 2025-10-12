using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;


namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IWorkService _workService;

        public HomeController(ICategoryService categoryService, IWorkService workService)
        {
            _categoryService = categoryService;
            _workService = workService;
        }
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllUIAsync();
            var works = await _workService.GetAllAsync();
            var recentWorks = await _workService.GetAllRecentAsync(4);
            var model = new HomeVM
            {
                Categories = categories,
                Works = works,
                RecentWorks = recentWorks
            };
            return View(model);
        }
    }
}
