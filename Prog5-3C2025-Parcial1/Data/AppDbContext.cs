using Microsoft.EntityFrameworkCore;
using Prog5_3C2025_Parcial1.Models;

namespace Prog5_3C2025_Parcial1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { 
        }
        public DbSet<Clientes> Clientes { get; set; } = default!;
        public DbSet<TipoEventos> TipoEventos { get; set; } = default!;
        public DbSet<Eventos> Eventos { get; set; } = default!;
        public DbSet<CategoriaEventos> CategoriaEventos { get; set; } = default!;
        public DbSet<Boletos> Boletos { get; set; } = default!;
        public DbSet<UbicacionBoletos> UbicacionBoletos { get; set; } = default!;
    }
}
