
using ControleDeLivro.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleDeLivro.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Livro> Livros { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

    }

}
