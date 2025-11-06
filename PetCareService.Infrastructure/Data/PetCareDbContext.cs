using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;

namespace PetCareService.Infrastructure.Data;

public class PetCareDbContext : IdentityDbContext
{
 public PetCareDbContext(DbContextOptions<PetCareDbContext> options) : base(options) {}

 public DbSet<Cliente> Clientes => Set<Cliente>();
 public DbSet<Mascota> Mascotas => Set<Mascota>();
 public DbSet<Veterinario> Veterinarios => Set<Veterinario>();
 public DbSet<Servicio> Servicios => Set<Servicio>();
 public DbSet<Consulta> Consultas => Set<Consulta>();
 public DbSet<DetalleConsulta> DetallesConsulta => Set<DetalleConsulta>();

 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
 base.OnModelCreating(modelBuilder);

 modelBuilder.Entity<Cliente>(e =>
 {
 e.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
 e.Property(p => p.Apellido).HasMaxLength(150).IsRequired();
 e.Property(p => p.Direccion).HasMaxLength(200);
 e.Property(p => p.Telefono).HasMaxLength(20);
 e.Property(p => p.Email).HasMaxLength(150);
 // Email único si no es nulo
 e.HasIndex(p => p.Email).IsUnique().HasFilter("[Email] IS NOT NULL");

 e.HasMany(p => p.Mascotas)
 .WithOne(m => m.Cliente)
 .HasForeignKey(m => m.ClienteId)
 .OnDelete(DeleteBehavior.Cascade);
 });

 modelBuilder.Entity<Mascota>(e =>
 {
 e.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
 e.Property(p => p.Especie).HasMaxLength(50).IsRequired();
 e.Property(p => p.Raza).HasMaxLength(50);
 e.Property(p => p.FechaNacimiento);
 // Unicidad: mismo cliente no puede tener2 mascotas con igual nombre
 e.HasIndex(p => new { p.ClienteId, p.Nombre }).IsUnique();

 e.HasMany(p => p.Consultas)
 .WithOne(c => c.Mascota)
 .HasForeignKey(c => c.MascotaId)
 .OnDelete(DeleteBehavior.Cascade);
 });

 modelBuilder.Entity<Veterinario>(e =>
 {
 e.Property(p => p.Nombre).HasMaxLength(120).IsRequired();
 e.Property(p => p.Apellido).HasMaxLength(150).IsRequired();
 e.Property(p => p.Matricula).HasMaxLength(50);
 e.Property(p => p.Telefono).HasMaxLength(20);
 e.Property(p => p.Email).HasMaxLength(150);
 // Matricula y Email únicos (permiten NULLs)
 e.HasIndex(p => p.Matricula).IsUnique().HasFilter("[Matricula] IS NOT NULL");
 e.HasIndex(p => p.Email).IsUnique().HasFilter("[Email] IS NOT NULL");

 e.HasMany(p => p.Consultas)
 .WithOne(c => c.Veterinario)
 .HasForeignKey(c => c.VeterinarioId)
 .OnDelete(DeleteBehavior.Cascade); // cascada al eliminar veterinario
 });

 modelBuilder.Entity<Servicio>(e =>
 {
 e.Property(p => p.Nombre).HasMaxLength(150).IsRequired();
 e.Property(p => p.Descripcion).HasMaxLength(300);
 e.Property(p => p.CostoBase).HasPrecision(18,2);
 // Nombre de servicio único
 e.HasIndex(p => p.Nombre).IsUnique();
 });

 modelBuilder.Entity<Consulta>(e =>
 {
 e.Property(p => p.Observaciones).HasMaxLength(500);
 e.Property(p => p.Total).HasPrecision(18,2);
 e.Property(p => p.Fecha).IsRequired();

 // Índice único por mascota y día (evita repetir consulta el mismo día)
 e.Property<DateTime>("FechaDia")
 .HasColumnType("date")
 .HasComputedColumnSql("CONVERT(date, [Fecha])", stored: true);
 e.HasIndex("MascotaId", "FechaDia").IsUnique();

 e.HasMany(p => p.Detalles)
 .WithOne(d => d.Consulta)
 .HasForeignKey(d => d.ConsultaId)
 .OnDelete(DeleteBehavior.Cascade);
 });

 modelBuilder.Entity<DetalleConsulta>(e =>
 {
 e.Property(p => p.Cantidad).IsRequired();
 e.Property(p => p.PrecioUnitario).HasPrecision(18,2);
 e.Property(p => p.Subtotal).HasPrecision(18,2);
 // Evitar repetir mismo servicio dos veces en una consulta
 e.HasIndex(p => new { p.ConsultaId, p.ServicioId }).IsUnique();

 e.HasOne(d => d.Servicio)
 .WithMany(s => s.Detalles)
 .HasForeignKey(d => d.ServicioId)
 .OnDelete(DeleteBehavior.Cascade); // cascada al eliminar servicio
 });
 }
}