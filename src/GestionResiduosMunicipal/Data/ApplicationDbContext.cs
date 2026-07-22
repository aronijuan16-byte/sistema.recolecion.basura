using GestionResiduosMunicipal.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionResiduosMunicipal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        // ==========================
        // TABLAS PRINCIPALES
        // ==========================

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<Ciudadano> Ciudadanos => Set<Ciudadano>();

        public DbSet<Conductor> Conductores => Set<Conductor>();

        public DbSet<Administrador> Administradores => Set<Administrador>();



        // ==========================
        // GESTIÓN DE RESIDUOS
        // ==========================

        public DbSet<Camion> Camiones => Set<Camion>();

        public DbSet<Ruta> Rutas => Set<Ruta>();

        public DbSet<AsignacionRuta> AsignacionesRuta => Set<AsignacionRuta>();

        public DbSet<UbicacionGps> UbicacionesGps => Set<UbicacionGps>();

        public DbSet<Alerta> Alertas => Set<Alerta>();



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            // ==========================
            // USUARIO
            // ==========================

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasIndex(u => u.Email)
                      .IsUnique();


                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_usuarios_rol",
                    "rol IN ('ciudadano','conductor','admin')"));
            });



            // ==========================
            // CIUDADANO
            // ==========================

            modelBuilder.Entity<Ciudadano>(entity =>
            {
                entity.HasIndex(c => c.IdUsuario)
                      .IsUnique();


                entity.HasOne(c => c.Usuario)
                      .WithOne(u => u.Ciudadano)
                      .HasForeignKey<Ciudadano>(c => c.IdUsuario)
                      .OnDelete(DeleteBehavior.Cascade);

            });



            // ==========================
            // CONDUCTOR
            // ==========================

            modelBuilder.Entity<Conductor>(entity =>
            {
                entity.HasIndex(c => c.IdUsuario)
                      .IsUnique();


                entity.HasOne(c => c.Usuario)
                      .WithOne(u => u.Conductor)
                      .HasForeignKey<Conductor>(c => c.IdUsuario)
                      .OnDelete(DeleteBehavior.Cascade);

            });



            // ==========================
            // ADMINISTRADOR
            // ==========================

            modelBuilder.Entity<Administrador>(entity =>
            {
                entity.HasIndex(a => a.IdUsuario)
                      .IsUnique();


                entity.HasOne(a => a.Usuario)
                      .WithOne(u => u.Administrador)
                      .HasForeignKey<Administrador>(a => a.IdUsuario)
                      .OnDelete(DeleteBehavior.Cascade);

            });



            // ==========================
            // TABLAS RESIDUOS
            // ==========================

            modelBuilder.Entity<Camion>()
                .ToTable("camiones");


            modelBuilder.Entity<Ruta>()
                .ToTable("rutas");


            modelBuilder.Entity<AsignacionRuta>()
                .ToTable("asignaciones_ruta");


            modelBuilder.Entity<UbicacionGps>()
                .ToTable("ubicaciones_gps");



            // ==========================
            // ALERTAS RF-08
            // ==========================

            modelBuilder.Entity<Alerta>(entity =>
            {
                entity.ToTable("alertas");


                entity.HasOne(a => a.Usuario)
                      .WithMany()
                      .HasForeignKey(a => a.IdUsuario)
                      .OnDelete(DeleteBehavior.Restrict);



                entity.HasOne(a => a.Camion)
                      .WithMany()
                      .HasForeignKey(a => a.IdCamion)
                      .OnDelete(DeleteBehavior.Restrict);

            });



            // ==========================
            // PRECISIÓN DECIMALES
            // ==========================

            modelBuilder.Entity<UbicacionGps>()
                .Property(u => u.Latitud)
                .HasPrecision(10, 8);


            modelBuilder.Entity<UbicacionGps>()
                .Property(u => u.Longitud)
                .HasPrecision(11, 8);


            modelBuilder.Entity<Ruta>()
                .Property(r => r.DistanciaKm)
                .HasPrecision(10, 2);


            modelBuilder.Entity<Alerta>()
                .Property(a => a.DistanciaMetros)
                .HasPrecision(10, 2);

        }
    }
}