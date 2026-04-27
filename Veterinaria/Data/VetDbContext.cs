using Microsoft.EntityFrameworkCore;
using Veterinaria.Models;

namespace Veterinaria.Data;

public class VetDbContext : DbContext
{
    public VetDbContext(DbContextOptions<VetDbContext> options) : base(options) { }

    public DbSet<Propietario> Propietarios { get; set; }
    public DbSet<Mascota> Mascotas { get; set; }
    public DbSet<Veterinario> Veterinarios { get; set; }
    public DbSet<Cita> Citas { get; set; }
    public DbSet<Tratamiento> Tratamientos { get; set; }
    public DbSet<Medicamento> Medicamentos { get; set; }
    public DbSet<TratamientoMedicamento> TratamientoMedicamentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── Propietario ──────────────────────────────────────────────────
        modelBuilder.Entity<Propietario>(e =>
        {
            e.HasIndex(p => p.Documento).IsUnique();
            e.HasIndex(p => p.Email).IsUnique();
        });

        // ── Veterinario ──────────────────────────────────────────────────
        modelBuilder.Entity<Veterinario>(e =>
        {
            e.HasIndex(v => new { v.Nombre, v.Especialidad }).IsUnique();
        });

        // ── Cita ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Cita>(e =>
        {
            e.Property(c => c.Estado)
             .HasConversion<string>(); // guarda el enum como texto en DB
        });

        // ── TratamientoMedicamento (clave compuesta) ──────────────────────
        modelBuilder.Entity<TratamientoMedicamento>(e =>
        {
            e.HasKey(tm => new { tm.TratamientoId, tm.MedicamentoId });

            e.HasOne(tm => tm.Tratamiento)
             .WithMany(t => t.TratamientoMedicamentos)
             .HasForeignKey(tm => tm.TratamientoId);

            e.HasOne(tm => tm.Medicamento)
             .WithMany(m => m.TratamientoMedicamentos)
             .HasForeignKey(tm => tm.MedicamentoId);
        });

        // ── Tratamiento (1-1 con Cita) ────────────────────────────────────
        modelBuilder.Entity<Tratamiento>(e =>
        {
            e.HasOne(t => t.Cita)
             .WithOne(c => c.Tratamiento)
             .HasForeignKey<Tratamiento>(t => t.CitaId);
        });
    }
}
