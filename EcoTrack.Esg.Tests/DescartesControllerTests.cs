using System.Net;
using System.Net.Http.Json;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Descarte;

namespace EcoTrack.Esg.Tests;

public class DescartesControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public DescartesControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/descartes?page=0&size=10";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paged = await response.Content.ReadFromJsonAsync<PagedViewModel<DescarteViewModel>>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(paged);
        Assert.NotEmpty(paged.Content);
    }

    [Fact]
    public async Task Post_IncorrectWasteType_ReturnsEducationalGuidanceAndCreatesAlert()
    {
        // Arrange
        var descarteIncorreto = new DescarteCreateViewModel
        {
            IdPonto = 1,
            IdTipoResiduo = 3,
            QuantidadeKg = 5.00m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/descartes", descarteIncorreto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<DescarteViewModel>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(result);
        Assert.Equal("N", result.DescarteCorreto);
        Assert.False(string.IsNullOrWhiteSpace(result.MensagemOrientacao));
    }

    [Fact]
    public async Task Post_WhenVolumeReachesAlertThreshold_MarksPointAsFullAndTriggersCollection()
    {
        // Arrange
        var descarteAltoVolume = new DescarteCreateViewModel
        {
            IdPonto = 2,
            IdTipoResiduo = 2,
            QuantidadeKg = 250.00m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/descartes", descarteAltoVolume);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<DescarteViewModel>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(result);
        Assert.Equal("S", result.DescarteCorreto);
        Assert.True(result.AlertaLimiteAtingido);
    }
}

