using Microsoft.EntityFrameworkCore;
using VelvetCore.API.Models;

namespace VelvetCore.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
    }
}