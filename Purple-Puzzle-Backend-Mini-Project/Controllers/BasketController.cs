using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Purple_Puzzle_Backend_Mini_Project.Data;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;

namespace Purple_Puzzle_Backend_Mini_Project.Controllers
{
    public class BasketController : Controller
    {
        private readonly IWorkService _workService;
        public BasketController(IWorkService workService)
        {
            _workService = workService;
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
                var dbWork = await _workService.GetByIdAsync(basketData.WorkId);
                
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


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var basketCookie = Request.Cookies["basket"];
            if (basketCookie == null) return NotFound();

            var basketDatas = JsonConvert.DeserializeObject<List<BasketVM>>(basketCookie);
            var itemToRemove = basketDatas.FirstOrDefault(x => x.WorkId == id);
            if (itemToRemove == null) return NotFound();

            basketDatas.Remove(itemToRemove);

            var updatedCookie = JsonConvert.SerializeObject(basketDatas);
            Response.Cookies.Append("basket", updatedCookie, new CookieOptions());

            return Ok();
        }
    }
}