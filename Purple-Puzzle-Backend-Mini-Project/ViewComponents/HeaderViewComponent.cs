using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Purple_Puzzle_Backend_Mini_Project.ViewModels;

namespace Purple_Puzzle_Backend_Mini_Project.ViewComponents
{
    public class HeaderViewComponent: ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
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
            int basketCount = basketDatas.Sum(b => b.WorkCount);
            double workPrice = basketDatas.Sum(p => p.Price * p.WorkCount);
            return await Task.FromResult(View(new HeaderVM {BasketCount = basketCount, WorkPrice = workPrice }));
        }
    }
}
