using System.Net;
using System.Net.Http.Json;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Notificacao;

namespace EcoTrack.Esg.Tests;

public class NotificacoesControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public NotificacoesControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/notificacoes?page=0&size=10";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paged = await response.Content.ReadFromJsonAsync<PagedViewModel<NotificacaoViewModel>>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(paged);
        Assert.NotEmpty(paged.Content);
    }

    [Fact]
    public async Task GetPendentes_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/notificacoes/pendentes";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode();
    }
}

