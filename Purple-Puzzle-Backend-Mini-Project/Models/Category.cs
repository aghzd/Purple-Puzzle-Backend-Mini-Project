namespace Purple_Puzzle_Backend_Mini_Project.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public string DataFilter { get; set; }
        public ICollection<Work> Works { get; set; }
    }
}
