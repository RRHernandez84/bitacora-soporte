using Detecno.Bitacora.Domain.Entities;
using Detecno.Bitacora.Domain.Enums;
using Detecno.Bitacora.Domain.Exceptions;

namespace Detecno.Bitacora.Tests.Domain;

public class SupportRequestStatusTransitionTests
{
    private static SupportRequest CreateSupportRequest(SupportStatus status)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return new SupportRequest
        {
            Id = Guid.NewGuid(),
            Folio = "BS-2026-0001",
            Requester = "Juan Pérez",
            Category = SupportCategory.Hardware,
            Description = "No enciende el monitor.",
            Status = status,
            CreatedAt = createdAt,
            UpdatedAt = createdAt
        };
    }

    [Theory]
    [InlineData(SupportStatus.Abierta, SupportStatus.EnProceso)]
    [InlineData(SupportStatus.Abierta, SupportStatus.Resuelta)]
    [InlineData(SupportStatus.Abierta, SupportStatus.Cancelada)]
    [InlineData(SupportStatus.EnProceso, SupportStatus.Abierta)]
    [InlineData(SupportStatus.EnProceso, SupportStatus.Resuelta)]
    [InlineData(SupportStatus.EnProceso, SupportStatus.Cancelada)]
    [InlineData(SupportStatus.Resuelta, SupportStatus.Abierta)]
    public void ChangeStatus_ConTransicionValida_ActualizaStatusYUpdatedAt(SupportStatus from, SupportStatus to)
    {
        var supportRequest = CreateSupportRequest(from);
        var utcNow = supportRequest.UpdatedAt.AddDays(1);

        supportRequest.ChangeStatus(to, utcNow);

        Assert.Equal(to, supportRequest.Status);
        Assert.Equal(utcNow, supportRequest.UpdatedAt);
    }

    [Theory]
    [InlineData(SupportStatus.Abierta, SupportStatus.Abierta)]
    [InlineData(SupportStatus.EnProceso, SupportStatus.EnProceso)]
    [InlineData(SupportStatus.Resuelta, SupportStatus.Resuelta)]
    [InlineData(SupportStatus.Resuelta, SupportStatus.EnProceso)]
    [InlineData(SupportStatus.Resuelta, SupportStatus.Cancelada)]
    [InlineData(SupportStatus.Cancelada, SupportStatus.Abierta)]
    [InlineData(SupportStatus.Cancelada, SupportStatus.EnProceso)]
    [InlineData(SupportStatus.Cancelada, SupportStatus.Resuelta)]
    [InlineData(SupportStatus.Cancelada, SupportStatus.Cancelada)]
    public void ChangeStatus_ConTransicionInvalida_LanzaInvalidStatusTransitionException(SupportStatus from, SupportStatus to)
    {
        var supportRequest = CreateSupportRequest(from);

        Assert.Throws<InvalidStatusTransitionException>(() => supportRequest.ChangeStatus(to, DateTime.UtcNow));
    }

    [Fact]
    public void ChangeStatus_DesdeCancelada_HaciaEnProceso_NoEstaPermitido()
    {
        // Caso borde explícito: Cancelada es un estado terminal, ninguna transición es válida.
        var supportRequest = CreateSupportRequest(SupportStatus.Cancelada);

        var exception = Assert.Throws<InvalidStatusTransitionException>(
            () => supportRequest.ChangeStatus(SupportStatus.EnProceso, DateTime.UtcNow));

        Assert.Equal(SupportStatus.Cancelada, exception.From);
        Assert.Equal(SupportStatus.EnProceso, exception.To);
        Assert.Equal(SupportStatus.Cancelada, supportRequest.Status);
    }
}
