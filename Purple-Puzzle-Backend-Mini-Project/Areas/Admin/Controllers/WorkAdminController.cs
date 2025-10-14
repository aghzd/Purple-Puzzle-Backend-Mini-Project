using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Services;
using Purple_Puzzle_Backend_Mini_Project.Services.Interfaces;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Slider;
using Purple_Puzzle_Backend_Mini_Project.ViewModels.Work;

namespace Purple_Puzzle_Backend_Mini_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class WorkAdminController : Controller
    {
        private readonly IWorkService _workService;
        private readonly ICategoryService _categoryService;

        public WorkAdminController(IWorkService workService, ICategoryService categoryService)
        {
            _workService = workService;
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var works = await _workService.GetAllWorksAsync();
            if (works == null) return NotFound();
            return View(works);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllUIAsync();
            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllUIAsync();
                ViewBag.Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();
                return View(request);
            }

            foreach (var item in request.Images)
            {
                if (!item.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("UploadImages", "File type must be image");
                    return View();
                }
            }
            
            await _workService.CreateAsync(request);

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var work = await _workService.GetByIdAsync(id);
            if (work == null) return NotFound();
            var categories = await _categoryService.GetAllUIAsync();
            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
            var model = new WorkEditVM
            {
                Title = work.Title,
                Description = work.Description,
                Price = work.Price,
                CategoryId = work.CategoryId,
                CardText = work.CardText,
                ClassCategory = work.ClassCategory,
                ImagePath = work.WorkImages.Select(wi => wi.Name).ToList()
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkEditVM request)
        {
            var work = await _workService.GetByIdAsync(id);
            if (work == null) return NotFound();



            if (request.EditImages != null)
            {
                foreach (var item in request.EditImages)
                {
                    if (!item.ContentType.StartsWith("image/"))
                    {
                        ModelState.AddModelError("EditImage", "Only image files are allowed.");
                    }
                }
                
            }

            

            await _workService.EditAsync(work, request);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var work = await _workService.GetByIdAsync(id);
            if (work == null) return NotFound();
            await _workService.DeleteAsync(work);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var work = await _workService.GetByIdAsync(id);
            if (work == null) return NotFound();
            return View(work);
        }

    }
}