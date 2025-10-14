using System.ComponentModel.DataAnnotations;

namespace Purple_Puzzle_Backend_Mini_Project.ViewModels.Work
{
    public class WorkCreateVM
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public List<IFormFile> Images { get; set; } 
        public string CardText { get; set; }
        public string ClassCategory { get; set; }
        public int CategoryId { get; set; }
    }
}