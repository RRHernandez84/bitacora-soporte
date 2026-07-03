using System.Text.Json.Serialization;
using Detecno.Bitacora.Api.Endpoints;
using Detecno.Bitacora.Application;
using Detecno.Bitacora.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

// Configuración del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Bitácora de Soporte v1");
    });
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("GetHealth")
    .WithSummary("Verifica que la API esté disponible.");

app.MapSupportRequestEndpoints();

app.Run();

/// <summary>
/// Punto de entrada de la aplicación, expuesto para pruebas de integración con WebApplicationFactory.
/// </summary>
public partial class Program;
