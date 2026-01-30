using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CalculoSeguros.Infrastructure.Persistence;

public class SegurosDbContextFactory : IDesignTimeDbContextFactory<SegurosDbContext>
{
    public SegurosDbContext CreateDbContext(string[] args)
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "CalculoSeguros.WebApi");
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<SegurosDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Database=calculoseguros;Username=postgres;Password=postgres";
        optionsBuilder.UseNpgsql(connectionString);

        return new SegurosDbContext(optionsBuilder.Options);
    }
}
