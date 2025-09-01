using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Grupo12.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Equipo> Equipos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Equipo__3213E83F6577D24C");

            entity.ToTable("Equipo");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.apellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cantidad_jugadores).HasDefaultValue(0);
            entity.Property(e => e.nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
