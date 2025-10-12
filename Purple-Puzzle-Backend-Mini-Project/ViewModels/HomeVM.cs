using Purple_Puzzle_Backend_Mini_Project.Models;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Category;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<CategoryUIVM>  Categories { get; set; }
        public IEnumerable<WorkUIVM> Works { get; set; }
        public IEnumerable<RecentWorkVM> RecentWorks { get; set; }

    }
}