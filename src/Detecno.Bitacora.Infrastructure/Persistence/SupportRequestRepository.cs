using Detecno.Bitacora.Application.Abstractions;
using Detecno.Bitacora.Domain.Entities;
using Detecno.Bitacora.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Detecno.Bitacora.Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core del repositorio de solicitudes de soporte.
/// </summary>
public class SupportRequestRepository(AppDbContext context) : ISupportRequestRepository
{
    public Task<SupportRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.SupportRequests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<List<SupportRequest>> ListAsync(SupportStatus? status, SupportCategory? category, CancellationToken cancellationToken)
    {
        var query = context.SupportRequests.AsQueryable();

        if (status is not null)
        {
            query = query.Where(x => x.Status == status);
        }

        if (category is not null)
        {
            query = query.Where(x => x.Category == category);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task<string?> GetLastFolioOfYearAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"BS-{year}-";

        return context.SupportRequests
            .Where(x => x.Folio.StartsWith(prefix))
            .OrderByDescending(x => x.Folio)
            .Select(x => x.Folio)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(SupportRequest supportRequest, CancellationToken cancellationToken) =>
        await context.SupportRequests.AddAsync(supportRequest, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
