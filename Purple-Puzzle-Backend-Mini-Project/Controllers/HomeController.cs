using Microsoft.AspNetCore.Mvc;


namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
