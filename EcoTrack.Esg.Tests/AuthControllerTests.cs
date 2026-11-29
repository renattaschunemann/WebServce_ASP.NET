using System.Net;
using System.Net.Http.Json;
using EcoTrack.Esg.Api.ViewModels.Auth;

namespace EcoTrack.Esg.Tests;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostLogin_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/auth/login";
        var credentials = new LoginRequestViewModel
        {
            Login = "admin@ecotrack.com",
            Senha = "12345678"
        };

        // Act
        var response = await _client.PostAsJsonAsync(request, credentials);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tokenResult = await response.Content.ReadFromJsonAsync<TokenResponseViewModel>(CustomWebApplicationFactory.JsonOptions);
        Assert.NotNull(tokenResult);
        Assert.False(string.IsNullOrWhiteSpace(tokenResult.Token));
        Assert.Equal("ADMIN", tokenResult.Role);
    }
}

