using System.ComponentModel.DataAnnotations;

namespace Purple_Puzzle_Backend_Mini_Project.ViewModels.Account
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Email Or Username is required")]
        public string EmailOrUsername { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
