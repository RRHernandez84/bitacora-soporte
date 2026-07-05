using Detecno.Bitacora.Domain.Enums;
using Detecno.Bitacora.Domain.Exceptions;

namespace Detecno.Bitacora.Domain.Entities;

/// <summary>
/// Solicitud de soporte registrada en la bitácora.
/// </summary>
public class SupportRequest
{
    private static readonly Dictionary<SupportStatus, SupportStatus[]> AllowedTransitions = new()
    {
        [SupportStatus.Abierta] = [SupportStatus.EnProceso, SupportStatus.Resuelta, SupportStatus.Cancelada],
        [SupportStatus.EnProceso] = [SupportStatus.Abierta, SupportStatus.Resuelta, SupportStatus.Cancelada],
        [SupportStatus.Resuelta] = [SupportStatus.Abierta],
        [SupportStatus.Cancelada] = []
    };

    public Guid Id { get; set; }

    public string Folio { get; set; } = string.Empty;

    public string Requester { get; set; } = string.Empty;

    public SupportCategory Category { get; set; }

    public string Description { get; set; } = string.Empty;

    public SupportStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Cambia el estado de la solicitud si la transición es válida; en caso contrario
    /// lanza <see cref="InvalidStatusTransitionException"/>. Cambiar al mismo estado se rechaza.
    /// </summary>
    public void ChangeStatus(SupportStatus newStatus, DateTime utcNow)
    {
        if (!AllowedTransitions[Status].Contains(newStatus))
        {
            throw new InvalidStatusTransitionException(Status, newStatus);
        }

        Status = newStatus;
        UpdatedAt = utcNow;
    }
}
