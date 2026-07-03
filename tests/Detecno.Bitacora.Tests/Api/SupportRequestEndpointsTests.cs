using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Detecno.Bitacora.Application.Dtos;
using Detecno.Bitacora.Domain.Enums;
using Detecno.Bitacora.Domain.ValueObjects;

namespace Detecno.Bitacora.Tests.Api;

public class SupportRequestEndpointsTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly CustomWebApplicationFactory _factory = new();
    private readonly HttpClient _client;

    public SupportRequestEndpointsTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private async Task<SupportRequestResponse> CreateSupportRequestAsync(
        string requester = "Juan Pérez",
        string category = "Hardware",
        string description = "No enciende el monitor.")
    {
        var response = await _client.PostAsJsonAsync("/api/support-requests", new { requester, category, description });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<SupportRequestResponse>(JsonOptions);
        return body ?? throw new InvalidOperationException("Respuesta vacía al crear la solicitud.");
    }

    [Fact]
    public async Task Post_CreaSolicitud_Devuelve201ConFolioYStatusAbierta()
    {
        var response = await _client.PostAsJsonAsync("/api/support-requests", new
        {
            requester = "Ana Torres",
            category = "Software",
            description = "El correo no sincroniza."
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<SupportRequestResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.True(Folio.IsValid(body!.Folio));
        Assert.Equal(SupportStatus.Abierta, body.Status);
    }

    [Fact]
    public async Task GetById_ConIdInexistente_Devuelve404()
    {
        var response = await _client.GetAsync($"/api/support-requests/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PatchStatus_ConTransicionInvalida_Devuelve409()
    {
        var created = await CreateSupportRequestAsync();

        var cancelResponse = await _client.PatchAsJsonAsync($"/api/support-requests/{created.Id}/status", new { status = "Cancelada" });
        cancelResponse.EnsureSuccessStatusCode();

        var invalidResponse = await _client.PatchAsJsonAsync($"/api/support-requests/{created.Id}/status", new { status = "EnProceso" });

        Assert.Equal(HttpStatusCode.Conflict, invalidResponse.StatusCode);
    }

    [Fact]
    public async Task PatchStatus_ConTransicionValida_Devuelve200YActualizaUpdatedAt()
    {
        var created = await CreateSupportRequestAsync();

        var response = await _client.PatchAsJsonAsync($"/api/support-requests/{created.Id}/status", new { status = "EnProceso" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<SupportRequestResponse>(JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(SupportStatus.EnProceso, body!.Status);
        Assert.True(body.UpdatedAt > created.UpdatedAt);
    }

    [Fact]
    public async Task Get_ConFiltrosDeStatusYCategory_DevuelveSoloLasCoincidencias()
    {
        var target = await CreateSupportRequestAsync(requester: "Filtro Objetivo", category: "Accesos", description: "No puede entrar al VPN.");
        await CreateSupportRequestAsync(requester: "Otro", category: "Otro", description: "Solicitud distinta.");
        await _client.PatchAsJsonAsync($"/api/support-requests/{target.Id}/status", new { status = "EnProceso" });

        var response = await _client.GetAsync("/api/support-requests?status=EnProceso&category=Accesos");
        response.EnsureSuccessStatusCode();

        var results = await response.Content.ReadFromJsonAsync<List<SupportRequestResponse>>(JsonOptions);
        Assert.NotNull(results);
        Assert.Contains(results!, x => x.Id == target.Id);
        Assert.All(results!, x =>
        {
            Assert.Equal(SupportStatus.EnProceso, x.Status);
            Assert.Equal(SupportCategory.Accesos, x.Category);
        });
    }
}
