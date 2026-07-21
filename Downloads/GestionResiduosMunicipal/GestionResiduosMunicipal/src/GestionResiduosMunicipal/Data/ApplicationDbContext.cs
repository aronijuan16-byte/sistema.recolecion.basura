using GestionResiduosMunicipal.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Data
{
    /// <summary>
    /// DbContext mapeado 1:1 sobre el esquema SQL Server ya existente
    /// (ver Database/schema.sql). Solo se exponen aquí las tablas que
    /// cubren RF-01 (Gestión de Usuarios) y RF-02 (Geolocalización).
    /// Las tablas de reportes y servicios_especiales se añadirán cuando
    /// se implementen RF-03 y RF-04.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Ciudadano> Ciudadanos => Set<Ciudadano>();
        public DbSet<Conductor> Conductores => Set<Conductor>();
        public DbSet<Administrador> Administradores => Set<Administrador>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_usuarios_rol",
                    "rol IN ('ciudadano', 'conductor', 'admin')"));
            });

            modelBuilder.Entity<Ciudadano>(entity =>
            {
                entity.HasIndex(c => c.IdUsuario).IsUnique();
                entity.HasOne(c => c.Usuario)
                      .WithOne(u => u.Ciudadano)
                      .HasForeignKey<Ciudadano>(c => c.IdUsuario)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Conductor>(entity =>
            {
                entity.HasIndex(c => c.IdUsuario).IsUnique();
                entity.HasOne(c => c.Usuario)
                      .WithOne(u => u.Conductor)
                      .HasForeignKey<Conductor>(c => c.IdUsuario)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Administrador>(entity =>
            {
                entity.HasIndex(a => a.IdUsuario).IsUnique();
                entity.HasOne(a => a.Usuario)
                      .WithOne(u => u.Administrador)
                      .HasForeignKey<Administrador>(a => a.IdUsuario)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
