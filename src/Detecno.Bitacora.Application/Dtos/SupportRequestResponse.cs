using Detecno.Bitacora.Domain.Entities;
using Detecno.Bitacora.Domain.Enums;

namespace Detecno.Bitacora.Application.Dtos;

/// <summary>
/// Representación de una solicitud de soporte devuelta por la API.
/// </summary>
public record SupportRequestResponse(
    Guid Id,
    string Folio,
    string Requester,
    SupportCategory Category,
    string Description,
    SupportStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static SupportRequestResponse FromEntity(SupportRequest entity) => new(
        entity.Id,
        entity.Folio,
        entity.Requester,
        entity.Category,
        entity.Description,
        entity.Status,
        entity.CreatedAt,
        entity.UpdatedAt);
}
