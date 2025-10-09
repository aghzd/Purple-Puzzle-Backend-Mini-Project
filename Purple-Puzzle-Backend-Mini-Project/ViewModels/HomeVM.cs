using Purple_Puzzle_Backend_Mini_Project.Models;

namespace Purple_Puzzle_Backend_Mini_Project.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Slider> Sliders { get; set; }
        public SliderImage SliderImage { get; set; }
    }
}
