using Microsoft.AspNetCore.Identity;

namespace Purple_Puzzle_Backend_Mini_Project.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
