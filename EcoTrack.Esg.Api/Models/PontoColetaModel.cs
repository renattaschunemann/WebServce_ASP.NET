using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EcoTrack.Esg.Api.Models.Enums;

namespace EcoTrack.Esg.Api.Models;

[Table("TB_PONTO_COLETA")]
public class PontoColetaModel
{
    [Key]
    [Column("id_ponto")]
    public long Id { get; set; }

    [Required]
    [Column("id_tipo_residuo")]
    public long IdTipoResiduo { get; set; }

    [ForeignKey(nameof(IdTipoResiduo))]
    public TipoResiduoModel? TipoResiduo { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("localizacao")]
    public string Localizacao { get; set; } = string.Empty;

    [Required]
    [Column("capacidade_kg", TypeName = "decimal(10,2)")]
    public decimal CapacidadeKg { get; set; }

    [Required]
    [Column("limite_alerta_kg", TypeName = "decimal(10,2)")]
    public decimal LimiteAlertaKg { get; set; }

    [Required]
    [Column("volume_atual_kg", TypeName = "decimal(10,2)")]
    public decimal VolumeAtualKg { get; set; } = 0m;

    [Required]
    [Column("status")]
    public StatusPonto Status { get; set; } = StatusPonto.ATIVO;

    public ICollection<DescarteModel> Descartes { get; set; } = new List<DescarteModel>();
    public ICollection<ColetaModel> Coletas { get; set; } = new List<ColetaModel>();
    public ICollection<NotificacaoModel> Notificacoes { get; set; } = new List<NotificacaoModel>();
}

