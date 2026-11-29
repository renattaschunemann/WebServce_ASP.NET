using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoTrack.Esg.Api.Models;

[Table("TB_DESCARTE")]
public class DescarteModel
{
    [Key]
    [Column("id_descarte")]
    public long Id { get; set; }

    [Required]
    [Column("id_ponto")]
    public long IdPonto { get; set; }

    [ForeignKey(nameof(IdPonto))]
    public PontoColetaModel? PontoColeta { get; set; }

    [Required]
    [Column("id_tipo_residuo")]
    public long IdTipoResiduo { get; set; }

    [ForeignKey(nameof(IdTipoResiduo))]
    public TipoResiduoModel? TipoResiduo { get; set; }

    [Required]
    [Column("quantidade_kg", TypeName = "decimal(10,2)")]
    public decimal QuantidadeKg { get; set; }

    [Required]
    [Column("data_descarte")]
    public DateTime DataDescarte { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(1)]
    [Column("descarte_correto")]
    public string DescarteCorreto { get; set; } = "S";
}

