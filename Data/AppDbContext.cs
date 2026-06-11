using GymAI.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymAI.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<PerfilAluno> PerfisAlunos => Set<PerfilAluno>();
    public DbSet<Treino> Treinos => Set<Treino>();
    public DbSet<TreinoDia> TreinosDias => Set<TreinoDia>();
    public DbSet<TreinoExercicio> TreinosExercicios => Set<TreinoExercicio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<PerfilAluno>(entity =>
        {
            entity.ToTable("PerfisAlunos");
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Usuario).WithOne(x => x.PerfilAluno).HasForeignKey<PerfilAluno>(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Treino>(entity =>
        {
            entity.ToTable("Treinos");
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Usuario).WithMany(x => x.Treinos).HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TreinoDia>(entity =>
        {
            entity.ToTable("TreinosDias");
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Treino).WithMany(x => x.Dias).HasForeignKey(x => x.TreinoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TreinoExercicio>(entity =>
        {
            entity.ToTable("TreinosExercicios");
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.TreinoDia).WithMany(x => x.Exercicios).HasForeignKey(x => x.TreinoDiaId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
