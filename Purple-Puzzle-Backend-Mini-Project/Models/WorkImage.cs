namespace Purple_Puzzle_Backend_Mini_Project.Models
{
    public class WorkImage:BaseEntity
    {
        public string Name { get; set; }
        public bool IsMain { get; set; }
        public bool IsRecent { get; set; }
        public int WorkId { get; set; }
        public Work Work { get; set; }
    }
}
