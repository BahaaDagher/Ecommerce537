using Ecommerce537.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce537.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products{ get; set; }
        public DbSet<ProductColor> ProductColors { get; set; }
        public DbSet<ProductSubImage> ProductSubImages { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;initial catalog = Ecommerce537;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;"); 
        }
    }
}
