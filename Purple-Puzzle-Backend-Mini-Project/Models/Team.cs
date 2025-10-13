using Microsoft.CodeAnalysis.Options;

namespace Purple_Puzzle_Backend_Mini_Project.Models
{
    public class Team:BaseEntity
    {
        public string Name { get; set; }
        public string Job { get; set; }
        public string Image { get; set; }
    }
}