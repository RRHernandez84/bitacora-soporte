using Detecno.Bitacora.Domain.Enums;

namespace Detecno.Bitacora.Application.Dtos;

/// <summary>
/// Datos de entrada para registrar una nueva solicitud de soporte.
/// </summary>
public record CreateSupportRequestDto(string Requester, SupportCategory Category, string Description);
