using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;

namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class BasketController : Controller
    {
        private readonly AppDbContext _context;
        public BasketController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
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

            List<BasketItemVM> basketItems = [];
            foreach (var basketData in basketDatas)
            {
                var dbWork = await _context.Works.Include(m => m.Category)
                    .Include(m => m.WorkImages).FirstOrDefaultAsync(m => m.Id == basketData.WorkId);   
                                                                                                               
                if (dbWork == null)
                {
                    return NotFound();
                }
                basketItems.Add(new BasketItemVM
                {
                    WorkId = dbWork.Id,
                    WorkName = dbWork.Title,
                    WorkPrice = dbWork.Price,
                    WorkCount = basketData.WorkCount,
                    WorkImage = dbWork.WorkImages.FirstOrDefault(m => m.IsMain).Name,
                    CategoryName = dbWork.Category.Name,
                });
            }

            BasketUIVM response = new BasketUIVM
            {
                Items = basketItems,
                Total = basketItems.Sum(m => m.WorkPrice * m.WorkCount)
            };

            return View(response);
        }

    }
}