using CalculoSeguros.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalculoSeguros.Infrastructure.Persistence;

public class SegurosDbContext : DbContext
{
    public SegurosDbContext(DbContextOptions<SegurosDbContext> options) : base(options) { }

    public DbSet<Seguro> Seguros => Set<Seguro>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Segurado> Segurados => Set<Segurado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Veiculo>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Valor).HasPrecision(18, 2);
            e.Property(x => x.MarcaModelo).HasMaxLength(200);
        });

        modelBuilder.Entity<Segurado>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(200);
            e.Property(x => x.Cpf).HasMaxLength(14);
            e.HasIndex(x => x.Cpf).IsUnique();
        });

        modelBuilder.Entity<Seguro>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TaxaRisco).HasPrecision(18, 6);
            e.Property(x => x.PremioRisco).HasPrecision(18, 2);
            e.Property(x => x.PremioPuro).HasPrecision(18, 2);
            e.Property(x => x.PremioComercial).HasPrecision(18, 2);
            e.HasOne(x => x.Veiculo).WithMany(v => v.Seguros).HasForeignKey(x => x.VeiculoId);
            e.HasOne(x => x.Segurado).WithMany(s => s.Seguros).HasForeignKey(x => x.SeguradoId);
        });
    }
}
