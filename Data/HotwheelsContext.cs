using Microsoft.EntityFrameworkCore;
using HotwheelsCollector.Admin.Models;

namespace HotwheelsCollector.Admin.Data
{
    public class HotwheelsContext : DbContext
    {
        public HotwheelsContext(DbContextOptions<HotwheelsContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Hotwheel> Hotwheels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Categoria
            modelBuilder.Entity<Categoria>()
                .Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            // Configuración de Hotwheel
            modelBuilder.Entity<Hotwheel>()
                .HasIndex(h => h.IdTecnico)
                .IsUnique();

            modelBuilder.Entity<Hotwheel>()
                .HasOne(h => h.Categoria)
                .WithMany(c => c.Hotwheels)
                .HasForeignKey(h => h.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
