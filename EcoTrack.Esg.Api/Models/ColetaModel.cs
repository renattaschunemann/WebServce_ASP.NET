using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EcoTrack.Esg.Api.Models.Enums;

namespace EcoTrack.Esg.Api.Models;

[Table("TB_COLETA")]
public class ColetaModel
{
    [Key]
    [Column("id_coleta")]
    public long Id { get; set; }

    [Required]
    [Column("id_ponto")]
    public long IdPonto { get; set; }

    [ForeignKey(nameof(IdPonto))]
    public PontoColetaModel? PontoColeta { get; set; }

    [Required]
    [Column("data_solicitacao")]
    public DateTime DataSolicitacao { get; set; } = DateTime.UtcNow;

    [Column("data_coleta")]
    public DateTime? DataColeta { get; set; }

    [Column("quantidade_coletada_kg", TypeName = "decimal(10,2)")]
    public decimal? QuantidadeColetadaKg { get; set; }

    [Required]
    [Column("status")]
    public StatusColeta Status { get; set; } = StatusColeta.SOLICITADA;
}

