using LabReservation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabReservation.Infrastructure.Context;

public class LabReservationContext : DbContext
{
    public LabReservationContext(DbContextOptions<LabReservationContext> options)
        : base(options)
    {
    }

    public DbSet<Estudiante> Estudiantes { get; set; } = null!;
    public DbSet<Laboratorio> Laboratorios { get; set; } = null!;
    public DbSet<Computadora> Computadoras { get; set; } = null!;
    public DbSet<Reserva> Reservas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasIndex(e => e.Matricula).IsUnique();
        });

        modelBuilder.Entity<Laboratorio>(entity =>
        {
            entity.Property(l => l.Tipo).HasConversion<string>();
        });

        modelBuilder.Entity<Computadora>(entity =>
        {
            entity.HasOne(c => c.Laboratorio)
                  .WithMany(l => l.Computadoras)
                  .HasForeignKey(c => c.LaboratorioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.Property(r => r.Estado).HasConversion<string>();

            entity.HasOne(r => r.Estudiante)
                  .WithMany(e => e.Reservas)
                  .HasForeignKey(r => r.EstudianteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Laboratorio)
                  .WithMany(l => l.Reservas)
                  .HasForeignKey(r => r.LaboratorioId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Computadora)
                  .WithMany(c => c.Reservas)
                  .HasForeignKey(r => r.ComputadoraId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}