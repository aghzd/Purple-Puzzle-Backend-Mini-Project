using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Models;

namespace Purple_Puzzle_Backend_Mini_Project.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<SliderImage> SliderImages { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
