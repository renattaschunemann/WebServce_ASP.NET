using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Esg.Api.ViewModels.Descarte;

public class DescarteCreateViewModel
{
    [Required(ErrorMessage = "O ID do ponto de coleta é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "O ID do ponto de coleta deve ser válido.")]
    public long IdPonto { get; set; }

    [Required(ErrorMessage = "O ID do tipo de resíduo descartado é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "O ID do tipo de resíduo deve ser válido.")]
    public long IdTipoResiduo { get; set; }

    [Required(ErrorMessage = "A quantidade descartada em kg é obrigatória.")]
    [Range(0.01, 10000.0, ErrorMessage = "A quantidade descartada deve ser maior que zero.")]
    public decimal QuantidadeKg { get; set; }
}

public class DescarteViewModel
{
    public long Id { get; set; }
    public long IdPonto { get; set; }
    public string NomePonto { get; set; } = string.Empty;
    public long IdTipoResiduo { get; set; }
    public string NomeTipoResiduo { get; set; } = string.Empty;
    public decimal QuantidadeKg { get; set; }
    public DateTime DataDescarte { get; set; }
    public string DescarteCorreto { get; set; } = "S";
    public string? MensagemOrientacao { get; set; }
    public bool AlertaLimiteAtingido { get; set; }
}

