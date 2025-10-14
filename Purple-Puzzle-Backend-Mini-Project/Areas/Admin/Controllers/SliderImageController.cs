using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class SliderImageController : Controller
    {
        private readonly ISliderService _sliderService;
        public SliderImageController(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
        public async Task<IActionResult> Index()
        {
            var sliderImages = await _sliderService.GetSliderImagesAsync();
            return View(sliderImages);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sliderImage = await _sliderService.GetImageByIdAsync(id);
            if (sliderImage == null) return NotFound();
            var model = new SliderImageEditVM
            {
                ImagePath = sliderImage.Image
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SliderImageEditVM request)
        {
            var sliderImage = await _sliderService.GetImageByIdAsync(id);
            if (sliderImage == null) return NotFound();

            

            if (request.EditImage != null)
            {
                if (!request.EditImage.ContentType.StartsWith("image/"))
                {
                    ModelState.AddModelError("EditImage", "Only image files are allowed.");
                }
            }

            //if (!ModelState.IsValid)
            //{
            //    return View(request);
            //}

            await _sliderService.EditImageAsync(sliderImage, request);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var sliderImage = await _sliderService.GetImageByIdAsync(id);
            if (sliderImage == null) return NotFound();
            return View(sliderImage);
        }

    }
}