using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoTrack.Esg.Api.Models;

[Table("TB_TIPO_RESIDUO")]
public class TipoResiduoModel
{
    [Key]
    [Column("id_tipo_residuo")]
    public long Id { get; set; }

    [Required]
    [MaxLength(60)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(1)]
    [Column("reciclavel")]
    public string Reciclavel { get; set; } = "S";

    [Required]
    [MaxLength(200)]
    [Column("destinacao_correta")]
    public string DestinacaoCorreta { get; set; } = string.Empty;

    public ICollection<PontoColetaModel> PontosColeta { get; set; } = new List<PontoColetaModel>();
    public ICollection<DescarteModel> Descartes { get; set; } = new List<DescarteModel>();
}

