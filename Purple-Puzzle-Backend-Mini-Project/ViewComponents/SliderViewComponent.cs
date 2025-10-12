using Microsoft.AspNetCore.Mvc;
using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;

namespace Purple_Puzzle_Backend_Mini_Project.ViewComponents
{
    public class SliderViewComponent:ViewComponent
    {
        private readonly ISliderService _sliderService;
        public SliderViewComponent(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sliders = await _sliderService.GetAllAsync();
            var sliderImage = await _sliderService.GetSliderImagesAsync();
            SliderVCVM result = new ()
            {
                Sliders = sliders,
                SliderImage = sliderImage
            };
            return await Task.FromResult(View(result));
        }
    }
    public class SliderVCVM
    {
        public IEnumerable<SliderVM> Sliders { get; set; }
        public IEnumerable<SliderImageVM> SliderImage { get; set; }
    }
}
