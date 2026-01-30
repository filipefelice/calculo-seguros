using CalculoSeguros.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CalculoSeguros.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISeguroCalculationService, SeguroCalculationService>();
        services.AddScoped<ISeguroAppService, SeguroAppService>();
        return services;
    }
}
