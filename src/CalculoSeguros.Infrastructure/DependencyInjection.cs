using CalculoSeguros.Application.Interfaces;
using CalculoSeguros.Application.Services;
using CalculoSeguros.Infrastructure.Persistence;
using CalculoSeguros.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CalculoSeguros.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Database=calculoseguros;Username=postgres;Password=postgres";

        services.AddDbContext<SegurosDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ISeguroRepository, SeguroRepository>();
        services.AddScoped<IVeiculoRepository, VeiculoRepository>();
        services.AddScoped<ISeguradoRepository, SeguradoRepository>();

        return services;
    }
}
