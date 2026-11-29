using System.Net;
using System.Net.Http.Json;
using EcoTrack.Esg.Api.ViewModels.Dashboard;

namespace EcoTrack.Esg.Tests;

public class DashboardControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public DashboardControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/dashboard/indicadores";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var indicadores = await response.Content.ReadFromJsonAsync<IndicadoresEsgViewModel>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(indicadores);
        Assert.True(indicadores.TotalDescartes > 0);
        Assert.True(indicadores.TaxaConformidadePercentual > 0);
    }
}

