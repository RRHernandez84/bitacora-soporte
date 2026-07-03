using Detecno.Bitacora.Application.Abstractions;
using Detecno.Bitacora.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Detecno.Bitacora.Infrastructure;

/// <summary>
/// Registro de los servicios de infraestructura en el contenedor de DI.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Agrega el <see cref="AppDbContext"/> configurado con SQLite y el repositorio de solicitudes.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ISupportRequestRepository, SupportRequestRepository>();

        return services;
    }
}
