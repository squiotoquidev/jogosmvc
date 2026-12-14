using JogosMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace JogosMVC.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Jogo> Jogos { get; set; }
    }
}
