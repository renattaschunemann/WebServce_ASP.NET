using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Exceptions;
using EcoTrack.Esg.Api.Models;
using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.ViewModels.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EcoTrack.Esg.Api.Services;

public interface IAuthService
{
    Task<TokenResponseViewModel> LoginAsync(LoginRequestViewModel request);
    Task<TokenResponseViewModel> RegisterAsync(RegisterRequestViewModel request);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<TokenResponseViewModel> LoginAsync(LoginRequestViewModel request)
    {
        var login = request.Login.Trim().ToLowerInvariant();
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login.ToLower() == login);

        if (usuario == null || usuario.Senha != request.Senha)
        {
            throw new UnauthorizedDomainException("Credenciais inválidas: e-mail ou senha incorretos.");
        }

        return GenerateJwtToken(usuario);
    }

    public async Task<TokenResponseViewModel> RegisterAsync(RegisterRequestViewModel request)
    {
        var login = request.Login.Trim().ToLowerInvariant();
        var exists = await _context.Usuarios
            .AsNoTracking()
            .AnyAsync(u => u.Login.ToLower() == login);
        if (exists)
        {
            throw new BusinessRuleException($"Já existe um usuário registrado com o login '{login}'.");
        }

        var novoUsuario = new UsuarioModel
        {
            Login = login,
            Senha = request.Senha,
            Role = UserRole.CIDADAO
        };

        _context.Usuarios.Add(novoUsuario);
        await _context.SaveChangesAsync();

        return GenerateJwtToken(novoUsuario);
    }

    private TokenResponseViewModel GenerateJwtToken(UsuarioModel usuario)
    {
        var secretKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key must be configured.");
        var issuer = _configuration["Jwt:Issuer"] ?? "EcoTrack.Esg.Api";
        var audience = _configuration["Jwt:Audience"] ?? "EcoTrack.Esg.Clients";
        var expirationHours = int.TryParse(_configuration["Jwt:ExpirationHours"], out var h) ? h : 24;

        var key = Encoding.UTF8.GetBytes(secretKey);
        var expiresAt = DateTime.UtcNow.AddHours(expirationHours);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Login),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Login),
            new(ClaimTypes.Role, usuario.Role.ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);

        return new TokenResponseViewModel
        {
            Token = tokenHandler.WriteToken(securityToken),
            Tipo = "Bearer",
            Login = usuario.Login,
            Role = usuario.Role.ToString(),
            ExpiraEm = expiresAt
        };
    }
}

