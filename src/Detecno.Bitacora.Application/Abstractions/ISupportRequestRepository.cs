using Detecno.Bitacora.Domain.Entities;
using Detecno.Bitacora.Domain.Enums;

namespace Detecno.Bitacora.Application.Abstractions;

/// <summary>
/// Contrato de persistencia para las solicitudes de soporte.
/// </summary>
public interface ISupportRequestRepository
{
    Task<SupportRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<List<SupportRequest>> ListAsync(SupportStatus? status, SupportCategory? category, CancellationToken cancellationToken);

    /// <summary>
    /// Devuelve el último folio registrado para el año dado (o null si no hay ninguno), usado para calcular la siguiente secuencia.
    /// </summary>
    Task<string?> GetLastFolioOfYearAsync(int year, CancellationToken cancellationToken);

    Task AddAsync(SupportRequest supportRequest, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
