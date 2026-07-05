using Detecno.Bitacora.Domain.Enums;

namespace Detecno.Bitacora.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta un cambio de estado no permitido para una solicitud de soporte.
/// </summary>
public class InvalidStatusTransitionException(SupportStatus from, SupportStatus to)
    : Exception($"No se puede cambiar el estado de '{from}' a '{to}'.")
{
    public SupportStatus From { get; } = from;

    public SupportStatus To { get; } = to;
}
