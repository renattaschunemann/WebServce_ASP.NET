using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EcoTrack.Esg.Api.Models.Enums;

namespace EcoTrack.Esg.Api.Models;

[Table("TB_NOTIFICACAO")]
public class NotificacaoModel
{
    [Key]
    [Column("id_notificacao")]
    public long Id { get; set; }

    [Required]
    [Column("id_ponto")]
    public long IdPonto { get; set; }

    [ForeignKey(nameof(IdPonto))]
    public PontoColetaModel? PontoColeta { get; set; }

    [Column("id_descarte")]
    public long? IdDescarte { get; set; }

    [ForeignKey(nameof(IdDescarte))]
    public DescarteModel? Descarte { get; set; }

    [Required]
    [Column("tipo_notificacao")]
    public TipoNotificacao TipoNotificacao { get; set; }

    [Required]
    [MaxLength(400)]
    [Column("mensagem")]
    public string Mensagem { get; set; } = string.Empty;

    [Required]
    [Column("data_criacao")]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("status_envio")]
    public StatusNotificacao StatusEnvio { get; set; } = StatusNotificacao.PENDENTE;
}

