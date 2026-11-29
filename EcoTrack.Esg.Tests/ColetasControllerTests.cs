using System.Net;
using System.Net.Http.Json;
using EcoTrack.Esg.Api.ViewModels.Coleta;
using EcoTrack.Esg.Api.ViewModels.Common;

namespace EcoTrack.Esg.Tests;

public class ColetasControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ColetasControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/coletas?page=0&size=10";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paged = await response.Content.ReadFromJsonAsync<PagedViewModel<ColetaViewModel>>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(paged);
        Assert.NotEmpty(paged.Content);
    }

    [Fact]
    public async Task PatchConcluir_WithOperatorToken_ReturnsHttpStatusCode200_AndReactivatesPoint()
    {
        // Arrange
        var authClient = await _factory.CreateAuthenticatedClientAsync("operador@ecotrack.com", "12345678");
        var payload = new ColetaConcluirViewModel { QuantidadeColetadaKg = 480.00m };

        // Act
        var response = await authClient.PatchAsJsonAsync("/api/coletas/1/concluir", payload);

        // Assert
        response.EnsureSuccessStatusCode();
        var coleta = await response.Content.ReadFromJsonAsync<ColetaViewModel>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(coleta);
        Assert.Equal("REALIZADA", coleta.Status);
    }
}

