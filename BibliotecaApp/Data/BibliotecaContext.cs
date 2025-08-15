using Microsoft.EntityFrameworkCore;
using BibliotecaApp.Models;

namespace BibliotecaApp.Data
{
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<LibroVirtual> LibrosVirtuales { get; set; }
        public DbSet<LibroFisico> LibrosFisicos { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de relaciones
            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Prestamos)
                .HasForeignKey(p => p.UsuarioId);

            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.LibroVirtual)
                .WithMany()
                .HasForeignKey(p => p.LibroVirtualId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.LibroFisico)
                .WithMany()
                .HasForeignKey(p => p.LibroFisicoId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
