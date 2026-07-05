using Detecno.Bitacora.Application.Dtos;
using Detecno.Bitacora.Application.Services;
using Detecno.Bitacora.Domain.Enums;
using Detecno.Bitacora.Domain.Exceptions;

namespace Detecno.Bitacora.Api.Endpoints;

/// <summary>
/// Endpoints REST para la gestión de solicitudes de soporte.
/// </summary>
public static class SupportRequestEndpoints
{
    public static IEndpointRouteBuilder MapSupportRequestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/support-requests").WithTags("SupportRequests");

        group.MapPost("/", CreateAsync)
            .WithSummary("Registra una nueva solicitud de soporte.");

        group.MapGet("/", ListAsync)
            .WithSummary("Lista las solicitudes de soporte, con filtros opcionales por status y category.");

        group.MapGet("/{id:guid}", GetByIdAsync)
            .WithSummary("Obtiene una solicitud de soporte por su id.");

        group.MapPatch("/{id:guid}/status", ChangeStatusAsync)
            .WithSummary("Cambia el estado de una solicitud de soporte.");

        return app;
    }

    private static async Task<IResult> CreateAsync(
        CreateSupportRequestDto dto,
        SupportRequestService service,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(dto.Requester) || dto.Requester.Length > 120)
        {
            errors["requester"] = ["El campo 'requester' es obligatorio y debe tener entre 1 y 120 caracteres."];
        }

        if (string.IsNullOrWhiteSpace(dto.Description) || dto.Description.Length > 2000)
        {
            errors["description"] = ["El campo 'description' es obligatorio y debe tener entre 1 y 2000 caracteres."];
        }

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var response = await service.CreateAsync(dto, cancellationToken);

        return Results.Created($"/api/support-requests/{response.Id}", response);
    }

    private static async Task<IResult> ListAsync(
        string? status,
        string? category,
        SupportRequestService service,
        CancellationToken cancellationToken)
    {
        if (!TryParseEnumFilter<SupportStatus>(status, out var parsedStatus, out var statusError))
        {
            return statusError;
        }

        if (!TryParseEnumFilter<SupportCategory>(category, out var parsedCategory, out var categoryError))
        {
            return categoryError;
        }

        var results = await service.ListAsync(parsedStatus, parsedCategory, cancellationToken);
        return Results.Ok(results);
    }

    private static async Task<IResult> GetByIdAsync(Guid id, SupportRequestService service, CancellationToken cancellationToken)
    {
        var response = await service.GetByIdAsync(id, cancellationToken);
        return response is null ? NotFoundProblem(id) : Results.Ok(response);
    }

    private static async Task<IResult> ChangeStatusAsync(
        Guid id,
        UpdateStatusDto dto,
        SupportRequestService service,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await service.ChangeStatusAsync(id, dto.Status, cancellationToken);
            return response is null ? NotFoundProblem(id) : Results.Ok(response);
        }
        catch (InvalidStatusTransitionException ex)
        {
            return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Transición de estado inválida", detail: ex.Message);
        }
    }

    private static bool TryParseEnumFilter<TEnum>(string? rawValue, out TEnum? parsed, out IResult error)
        where TEnum : struct, Enum
    {
        if (rawValue is null)
        {
            parsed = null;
            error = null!;
            return true;
        }

        if (Enum.TryParse<TEnum>(rawValue, ignoreCase: true, out var value))
        {
            parsed = value;
            error = null!;
            return true;
        }

        parsed = null;
        error = Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Filtro inválido",
            detail: $"El valor '{rawValue}' no es válido para el filtro de tipo {typeof(TEnum).Name}.");
        return false;
    }

    private static IResult NotFoundProblem(Guid id) => Results.Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "No encontrado",
        detail: $"No existe una solicitud con id '{id}'.");
}
