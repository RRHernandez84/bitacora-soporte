using Detecno.Bitacora.Domain.Enums;

namespace Detecno.Bitacora.Domain.Entities;

/// <summary>
/// Solicitud de soporte registrada en la bitácora.
/// </summary>
public class SupportRequest
{
    public Guid Id { get; set; }

    public string Folio { get; set; } = string.Empty;

    public string Requester { get; set; } = string.Empty;

    public SupportCategory Category { get; set; }

    public string Description { get; set; } = string.Empty;

    public SupportStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
