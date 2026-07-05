using Detecno.Bitacora.Domain.Enums;

namespace Detecno.Bitacora.Application.Dtos;

/// <summary>
/// Datos de entrada para cambiar el estado de una solicitud de soporte.
/// </summary>
public record UpdateStatusDto(SupportStatus Status);
