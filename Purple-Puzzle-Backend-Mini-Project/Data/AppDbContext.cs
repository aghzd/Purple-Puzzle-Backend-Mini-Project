using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Purple_Puzzle_Backend_Mini_Project.Models;

namespace Purple_Puzzle_Backend_Mini_Project.Data
{
    public class AppDbContext: IdentityDbContext<AppUser>
    {
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<SliderImage> SliderImages { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<WorkImage> WorkImages { get; set; }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<OurPartner> OurPartners { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}