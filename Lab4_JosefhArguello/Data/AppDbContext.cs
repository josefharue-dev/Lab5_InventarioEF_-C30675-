using Microsoft.EntityFrameworkCore;
using Lab4_JosefhArguello.Models;

namespace Lab4_JosefhArguello.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}
