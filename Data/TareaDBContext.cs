using Microsoft.EntityFrameworkCore;
using PaginasRazorDB.Models;

namespace PaginasRazorDB.Data
{
    public class TareaDbContext : DbContext
    {
        public TareaDbContext(DbContextOptions<TareaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tarea> Tareas { get; set; }
    }
}

