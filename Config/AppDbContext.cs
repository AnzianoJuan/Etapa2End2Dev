using Microsoft.EntityFrameworkCore;
using EtapaDosAPI.Models;
using End2Dev.Etapa2.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace EtapaDosAPI.Config;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Proyecto> Proyectos { get; set; }
    public DbSet<Colaboracion> Colaboraciones { get; set; }
    public DbSet<HistoriaDeUsuario> HistoriasDeUsuario { get; set; }
    public DbSet<CriterioDeAceptacion> CriteriosDeAceptacion { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Índices únicos para evitar duplicados
        modelBuilder.Entity<Rol>()
            .HasIndex(r => r.Nombre)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.CorreoElectronico)
            .IsUnique();

        modelBuilder.Entity<Colaboracion>()
            .HasIndex(c => new { c.IdUsuario, c.IdProyecto })
            .IsUnique();

        // 2. Restricciones de columnas a nivel de base de datos
        modelBuilder.Entity<Rol>()
            .Property(r => r.Nombre)
            .HasMaxLength(50)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.CorreoElectronico)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Contrasena)
            .HasMaxLength(200)
            .IsRequired();

        modelBuilder.Entity<Proyecto>()
            .Property(p => p.Nombre)
            .HasMaxLength(120)
            .IsRequired();

        modelBuilder.Entity<Proyecto>()
            .Property(p => p.Descripcion)
            .HasMaxLength(500)
            .IsRequired();

        modelBuilder.Entity<HistoriaDeUsuario>()
            .Property(h => h.Titulo)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<HistoriaDeUsuario>()
            .Property(h => h.Descripcion)
            .HasMaxLength(1000)
            .IsRequired();

        modelBuilder.Entity<CriterioDeAceptacion>()
            .Property(c => c.Descripcion)
            .HasMaxLength(300)
            .IsRequired();

        // 3. Relaciones entre entidades
        // Proyecto (1) <-> HistoriaDeUsuario (N)
        modelBuilder.Entity<HistoriaDeUsuario>()
            .HasOne(h => h.Proyecto)
            .WithMany(p => p.Historias)
            .HasForeignKey(h => h.IdProyecto)
            .OnDelete(DeleteBehavior.Cascade);

        // Usuario (0..1 responsable) <-> HistoriaDeUsuario (N)
        modelBuilder.Entity<HistoriaDeUsuario>()
            .HasOne(h => h.Responsable)
            .WithMany()
            .HasForeignKey(h => h.IdResponsable)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        // HistoriaDeUsuario (1) <-> CriterioDeAceptacion (N)
        modelBuilder.Entity<CriterioDeAceptacion>()
            .HasOne(c => c.HistoriaUsuario)
            .WithMany(h => h.CriteriosAceptacion)
            .HasForeignKey(c => c.IdHistoriaUsuario)
            .OnDelete(DeleteBehavior.Cascade);

        // Proyecto (1) <-> Colaboracion (N)
        modelBuilder.Entity<Colaboracion>()
            .HasOne(c => c.Proyecto)
            .WithMany(p => p.Colaboraciones)
            .HasForeignKey(c => c.IdProyecto)
            .OnDelete(DeleteBehavior.Cascade);

        // Usuario (1) <-> Colaboracion (N)
        modelBuilder.Entity<Colaboracion>()
            .HasOne(c => c.Usuario)
            .WithMany()
            .HasForeignKey(c => c.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);

        // Rol (1) <-> Colaboracion (N)
        modelBuilder.Entity<Colaboracion>()
            .HasOne(c => c.Rol)
            .WithMany()
            .HasForeignKey(c => c.IdRol)
            .OnDelete(DeleteBehavior.Restrict);

        // 4. Datos iniciales (Seed) de roles
        modelBuilder.Entity<Rol>().HasData(
            new Rol { Id = 1, Nombre = "Administrador" },
            new Rol { Id = 2, Nombre = "Miembro" }
        );
    }
}