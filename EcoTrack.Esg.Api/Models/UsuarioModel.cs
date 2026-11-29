using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EcoTrack.Esg.Api.Models.Enums;

namespace EcoTrack.Esg.Api.Models;

[Table("TB_USUARIO")]
public class UsuarioModel
{
    [Key]
    [Column("id_usuario")]
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("login")]
    public string Login { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("senha")]
    public string Senha { get; set; } = string.Empty;

    [Required]
    [Column("role")]
    public UserRole Role { get; set; } = UserRole.CIDADAO;
}

