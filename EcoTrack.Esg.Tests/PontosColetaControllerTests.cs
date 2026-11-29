using System.Net;
using System.Net.Http.Json;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.PontoColeta;

namespace EcoTrack.Esg.Tests;

public class PontosColetaControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public PontosColetaControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/pontos-coleta?page=0&size=10";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paged = await response.Content.ReadFromJsonAsync<PagedViewModel<PontoColetaViewModel>>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(paged);
        Assert.NotEmpty(paged.Content);
    }

    [Fact]
    public async Task GetById_ReturnsHttpStatusCode200_WithOccupancyPercentage()
    {
        // Arrange
        var request = "/api/pontos-coleta/1";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode();
        var ponto = await response.Content.ReadFromJsonAsync<PontoColetaViewModel>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(ponto);
        Assert.True(ponto.PercentualOcupacao >= 0);
    }

    [Fact]
    public async Task Post_WhenLimiteAlertaExceedsCapacidade_Returns400ValidationError()
    {
        // Arrange
        var authClient = await _factory.CreateAuthenticatedClientAsync("operador@ecotrack.com", "12345678");
        var invalidPonto = new PontoColetaCreateViewModel
        {
            IdTipoResiduo = 1,
            Nome = "Ecoponto Inválido",
            Localizacao = "Av. Paulista, 999 - Bela Vista",
            CapacidadeKg = 100.00m,
            LimiteAlertaKg = 250.00m
        };

        // Act
        var response = await authClient.PostAsJsonAsync("/api/pontos-coleta", invalidPonto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

