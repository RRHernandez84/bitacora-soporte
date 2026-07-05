using Detecno.Bitacora.Application.Abstractions;
using Detecno.Bitacora.Application.Dtos;
using Detecno.Bitacora.Domain.Entities;
using Detecno.Bitacora.Domain.Enums;
using Detecno.Bitacora.Domain.ValueObjects;

namespace Detecno.Bitacora.Application.Services;

/// <summary>
/// Casos de uso sobre las solicitudes de soporte.
/// </summary>
public class SupportRequestService(ISupportRequestRepository repository)
{
    public async Task<SupportRequestResponse> CreateAsync(CreateSupportRequestDto dto, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var folio = await GenerateFolioAsync(now.Year, cancellationToken);

        var supportRequest = new SupportRequest
        {
            Id = Guid.NewGuid(),
            Folio = folio,
            Requester = dto.Requester,
            Category = dto.Category,
            Description = dto.Description,
            Status = SupportStatus.Abierta,
            CreatedAt = now,
            UpdatedAt = now
        };

        await repository.AddAsync(supportRequest, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return SupportRequestResponse.FromEntity(supportRequest);
    }

    public async Task<SupportRequestResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var supportRequest = await repository.GetByIdAsync(id, cancellationToken);
        return supportRequest is null ? null : SupportRequestResponse.FromEntity(supportRequest);
    }

    public async Task<List<SupportRequestResponse>> ListAsync(SupportStatus? status, SupportCategory? category, CancellationToken cancellationToken)
    {
        var supportRequests = await repository.ListAsync(status, category, cancellationToken);
        return supportRequests.Select(SupportRequestResponse.FromEntity).ToList();
    }

    /// <summary>
    /// Cambia el estado de la solicitud. Devuelve null si no existe. Deja propagar
    /// <see cref="Domain.Exceptions.InvalidStatusTransitionException"/> si la transición no es válida.
    /// </summary>
    public async Task<SupportRequestResponse?> ChangeStatusAsync(Guid id, SupportStatus newStatus, CancellationToken cancellationToken)
    {
        var supportRequest = await repository.GetByIdAsync(id, cancellationToken);
        if (supportRequest is null)
        {
            return null;
        }

        supportRequest.ChangeStatus(newStatus, DateTime.UtcNow);
        await repository.SaveChangesAsync(cancellationToken);

        return SupportRequestResponse.FromEntity(supportRequest);
    }

    private async Task<string> GenerateFolioAsync(int year, CancellationToken cancellationToken)
    {
        var lastFolio = await repository.GetLastFolioOfYearAsync(year, cancellationToken);
        var nextSequence = lastFolio is null ? 1 : Folio.ParseSequence(lastFolio) + 1;
        return Folio.Format(year, nextSequence);
    }
}
