using System.ComponentModel.DataAnnotations;
using EcoTrack.Esg.Api.Models.Enums;

namespace EcoTrack.Esg.Api.ViewModels.Auth;

public class LoginRequestViewModel
{
    [Required(ErrorMessage = "O login (e-mail) é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
    public string Senha { get; set; } = string.Empty;
}

public class RegisterRequestViewModel
{
    [Required(ErrorMessage = "O login (e-mail) é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.CIDADAO;
}

public class TokenResponseViewModel
{
    public string Token { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Bearer";
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
}

