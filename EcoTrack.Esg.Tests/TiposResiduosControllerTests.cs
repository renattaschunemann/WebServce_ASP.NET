using System.Net;
using System.Net.Http.Json;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Residuo;

namespace EcoTrack.Esg.Tests;

public class TiposResiduosControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public TiposResiduosControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/tipos-residuos?page=0&size=10";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paged = await response.Content.ReadFromJsonAsync<PagedViewModel<TipoResiduoViewModel>>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(paged);
        Assert.NotEmpty(paged.Content);
    }

    [Fact]
    public async Task GetById_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/tipos-residuos/1";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode();
        var item = await response.Content.ReadFromJsonAsync<TipoResiduoViewModel>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(item);
        Assert.Equal("Plástico", item.Nome);
    }

    [Fact]
    public async Task Post_WithoutToken_ReturnsHttpStatusCode401()
    {
        // Arrange
        var novoResiduo = new TipoResiduoCreateViewModel
        {
            Nome = "Baterias de Lítio",
            Reciclavel = "S",
            DestinacaoCorreta = "Logística reversa especializada em postos autorizados."
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tipos-residuos", novoResiduo);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithAdminToken_CreatesResourceSuccessfully()
    {
        // Arrange
        var authClient = await _factory.CreateAuthenticatedClientAsync("admin@ecotrack.com", "12345678");
        var novoResiduo = new TipoResiduoCreateViewModel
        {
            Nome = "Baterias e Pilhas Portáteis",
            Reciclavel = "S",
            DestinacaoCorreta = "Logística reversa obrigatória em postos e cooperativas especializadas."
        };

        // Act
        var response = await authClient.PostAsJsonAsync("/api/tipos-residuos", novoResiduo);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}

