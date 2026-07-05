using Detecno.Bitacora.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Detecno.Bitacora.Application;

/// <summary>
/// Registro de los servicios de aplicación en el contenedor de DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<SupportRequestService>();

        return services;
    }
}
