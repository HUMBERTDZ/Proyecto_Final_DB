using Veterinaria_DB.Models;

namespace Veterinaria_DB.Data;

using Microsoft.EntityFrameworkCore;

public class ClinicaContext : DbContext
{
    public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Mascota> Mascotas => Set<Mascota>();
    public DbSet<Veterinario> Veterinarios => Set<Veterinario>();
    public DbSet<Cita> Citas => Set<Cita>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<CitaServicio> CitaServicios => Set<CitaServicio>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Cliente>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Telefono).HasColumnType("varchar(20)");
            e.Property(x => x.Correo).HasMaxLength(120);
            e.Property(x => x.FechaRegistro).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()");
        });
        model.Entity<Mascota>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(60);
            e.Property(x => x.Especie).HasMaxLength(40);
            e.Property(x => x.Raza).HasMaxLength(60);
            e.Property(x => x.FechaNacimiento).HasColumnType("date");
            e.Property(x => x.Sexo).HasColumnType("char(1)");
            e.ToTable(t => t.HasCheckConstraint("CK_Mascota_Sexo", "[Sexo] IS NULL OR [Sexo] IN ('H','M','D')"));
            e.HasOne(x => x.Cliente).WithMany(x => x.Mascotas)
                .HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        });
        model.Entity<Veterinario>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(100);
            e.Property(x => x.CedulaProfesional).HasColumnType("varchar(30)");
            e.HasIndex(x => x.CedulaProfesional).IsUnique();
            e.Property(x => x.Telefono).HasColumnType("varchar(20)");
            e.Property(x => x.Correo).HasMaxLength(120);
            e.Property(x => x.Activo).HasDefaultValue(true);
        });
        model.Entity<Cita>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FechaHora).HasColumnType("datetime2");
            e.Property(x => x.Motivo).HasMaxLength(250);
            e.Property(x => x.Estado).HasMaxLength(20).HasDefaultValue("Programada");
            e.Property(x => x.Notas).HasMaxLength(1000);
            e.HasOne(x => x.Mascota).WithMany(x => x.Citas)
                .HasForeignKey(x => x.MascotaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Veterinario).WithMany(x => x.Citas)
                .HasForeignKey(x => x.VeterinarioId).OnDelete(DeleteBehavior.Restrict);
        });
        model.Entity<Servicio>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(80);
            e.HasIndex(x => x.Nombre).IsUnique();
            e.Property(x => x.Descripcion).HasMaxLength(250);
            e.Property(x => x.PrecioBase).HasPrecision(10, 2);
            e.Property(x => x.Activo).HasDefaultValue(true);
            e.ToTable(t => t.HasCheckConstraint("CK_Servicio_PrecioBase", "[PrecioBase] >= 0"));
        });
        model.Entity<CitaServicio>(e =>
        {
            e.HasKey(x => new { x.Id, x.ServicioId });
            e.Property(x => x.Cantidad).HasDefaultValue((short)1);
            e.Property(x => x.PrecioAplicado).HasPrecision(10, 2);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CitaServicio_Cantidad", "[Cantidad] > 0");
                t.HasCheckConstraint("CK_CitaServicio_Precio", "[PrecioAplicado] >= 0");
            });
            e.HasOne(x => x.Cita).WithMany(x => x.Servicios)
                .HasForeignKey(x => x.Id).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Servicio).WithMany(x => x.Citas)
                .HasForeignKey(x => x.ServicioId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}