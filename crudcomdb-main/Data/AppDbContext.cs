using Microsoft.EntityFrameworkCore;
using crudcomdb.Models;

namespace crudcomdb.Data 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Guitarra> Guitarras { get; set; }
    }
}