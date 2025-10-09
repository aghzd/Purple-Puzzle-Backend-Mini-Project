using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;


namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISliderService _sliderService;
        public HomeController(ISliderService slider)
        {
            _sliderService = slider;
        }
        public async Task<IActionResult> Index()
        {
            var sliders = await _sliderService.GetAllAsync();
            var sliderImage = await _sliderService.GetSliderImages();
            HomeVM result = new HomeVM()
            {
                Sliders = sliders,
                SliderImage = sliderImage
            };
            return View(result);
        }
    }
}
