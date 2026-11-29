using EcoTrack.Esg.Api.Services;
using EcoTrack.Esg.Api.ViewModels.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Controllers;

/// <summary>
/// Autenticação JWT e emissão de tokens Bearer com controle de perfis (ADMIN, OPERADOR, CIDADAO).
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Realiza autenticação do usuário e retorna um token Bearer JWT.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponseViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponseViewModel>> Login([FromBody] LoginRequestViewModel request)
    {
        var token = await _authService.LoginAsync(request);
        return Ok(token);
    }

    /// <summary>
    /// Registra um novo usuário para acesso à API e retorna o token JWT gerado.
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponseViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TokenResponseViewModel>> Register([FromBody] RegisterRequestViewModel request)
    {
        var token = await _authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, token);
    }
}

