namespace Purple_Puzzle_Backend_Mini_Project.Models
{
    public class Work:BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string CardText { get; set; }
        public string ClassCategory { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<WorkImage> WorkImages { get; set; }
    }
}
