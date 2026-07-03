using Detecno.Bitacora.Domain.Entities;
using Detecno.Bitacora.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Detecno.Bitacora.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core para la base de datos de la bitácora de soporte.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<SupportRequest> SupportRequests => Set<SupportRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SupportRequestConfiguration());
    }
}
