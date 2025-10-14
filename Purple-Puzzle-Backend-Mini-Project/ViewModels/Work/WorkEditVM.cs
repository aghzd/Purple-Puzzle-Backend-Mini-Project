namespace Purple_Puzzle_Backend_Mini_Project.ViewModels.Work
{
    public class WorkEditVM
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public List<IFormFile> EditImages { get; set; }
        public List<string> ImagePath { get; set; }
        public string CardText { get; set; }
        public string ClassCategory { get; set; }
        public int CategoryId { get; set; }
    }
}
