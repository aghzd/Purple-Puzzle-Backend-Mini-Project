using Purple_Puzzle_Backend_Mini_Project.ViewModels.Category;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.ViewModels
{
    public class OurWorkVM
    {
        public IEnumerable<CategoryUIVM> Categories { get; set; }
        public IEnumerable<WorkUIVM> Works { get; set; }
    }
}
