using Microsoft.EntityFrameworkCore;
using Web.Api.Models;


namespace Web.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Ciudad> Ciudades { get; set; }
        public DbSet<Contactar> Contactars { get; set; }
        public DbSet<Cotiza> Cotizas { get; set; }
        public DbSet<Encomienda> Encomiendas { get; set; }
        public DbSet<Pasaje> Pasajes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}
