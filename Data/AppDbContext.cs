using Microsoft.EntityFrameworkCore;
using NotasEscolares.Models;

namespace NotasEscolares.Data;

public class AppDbContext : DbContext
{
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Materia> Materias => Set<Materia>();
    public DbSet<Nota> Notas => Set<Nota>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(AppConfig.ConnectionString);

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Estudiante>(e =>
        {
            e.ToTable("Estudiantes");
            e.Property(x => x.Cedula).HasMaxLength(10).IsRequired();
            e.Property(x => x.Nombres).HasMaxLength(80).IsRequired();
            e.Property(x => x.Apellidos).HasMaxLength(80).IsRequired();
            e.Property(x => x.Email).HasMaxLength(120);
            e.Property(x => x.FechaNacimiento).HasColumnType("datetime2");
            e.HasIndex(x => x.Cedula).IsUnique();
        });

        mb.Entity<Materia>(e =>
        {
            e.ToTable("Materias");
            e.Property(x => x.Codigo).HasMaxLength(10).IsRequired();
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Docente).HasMaxLength(100);
            e.HasIndex(x => x.Codigo).IsUnique();
        });

        mb.Entity<Nota>(e =>
        {
            e.ToTable("Notas", t => t.HasCheckConstraint("CK_Nota_Valor", "Valor >= 0 AND Valor <= 10"));
            e.Property(x => x.Periodo).HasMaxLength(30).IsRequired();
            e.Property(x => x.Valor).HasPrecision(4, 2);
            e.Property(x => x.Fecha).HasColumnType("datetime2");
            e.Property(x => x.Observacion).HasMaxLength(250);
            e.HasIndex(x => new { x.EstudianteId, x.MateriaId, x.Periodo }).IsUnique();

            e.HasOne(x => x.Estudiante).WithMany(s => s.Notas)
             .HasForeignKey(x => x.EstudianteId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Materia).WithMany(m => m.Notas)
             .HasForeignKey(x => x.MateriaId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
