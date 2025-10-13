using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;


namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IWorkService _workService;
        private readonly AppDbContext _context;
        public HomeController(ICategoryService categoryService, IWorkService workService, AppDbContext context)
        {
            _categoryService = categoryService;
            _workService = workService;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllUIAsync();
            var works = await _workService.GetAllAsync();
            var recentWorks = await _workService.GetAllRecentAsync(4);
            var model = new HomeVM
            {
                Categories = categories,
                Works = works,
                RecentWorks = recentWorks
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddProductToBasket(int id)
        {
            List<BasketVM> basketDatas;
            if (Request.Cookies["basket"] != null)
            {
                basketDatas = JsonConvert.DeserializeObject<List<BasketVM>>(Request.Cookies["basket"]);
            }
            else
            {
                basketDatas = new List<BasketVM>();
            }
            var product = await _context.Works.FindAsync(id);

            var existProduct = basketDatas.FirstOrDefault(b => b.WorkId == id);

            if (existProduct != null)
            {
                existProduct.WorkCount++;
            }
            else
            {
                basketDatas.Add(new BasketVM { WorkId = id, WorkCount = 1, Price = product.Price });
            }


            Response.Cookies.Append("basket", JsonConvert.SerializeObject(basketDatas));

            int count = basketDatas.Sum(b => b.WorkCount);
            double total = basketDatas.Sum(b => b.WorkCount * b.Price);
            return Ok(new { count, total });
        }
    }
}