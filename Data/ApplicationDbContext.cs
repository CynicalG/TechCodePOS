using Microsoft.EntityFrameworkCore;
using TechCodePOS.Models;

namespace TechCodePOS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        
        public DbSet<Producto> Productos { get; set; }

        
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<DetalleFactura>().ToTable("DetallesFactura");
            modelBuilder.Entity<Factura>().ToTable("Facturas");
        }
    } 
}
