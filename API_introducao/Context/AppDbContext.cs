using Microsoft.EntityFrameworkCore;
using API_introducao.Models;
namespace API_introducao.Context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options):base(options)
        { 
            
        }
        public DbSet<Plano> Planos {  get; set; } 
        public DbSet<Exercicio> Exercicios { get; set; }
    }
}
