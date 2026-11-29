using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Esg.Api.ViewModels.Residuo;

public class TipoResiduoCreateViewModel
{
    [Required(ErrorMessage = "O nome do tipo de resíduo é obrigatório.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 60 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O indicador de reciclável ('S' ou 'N') é obrigatório.")]
    [RegularExpression("^[sSnN]$", ErrorMessage = "O campo reciclavel deve ser 'S' ou 'N'.")]
    public string Reciclavel { get; set; } = "S";

    [Required(ErrorMessage = "A destinação correta recomendada é obrigatória.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "A destinação correta deve ter entre 5 e 200 caracteres.")]
    public string DestinacaoCorreta { get; set; } = string.Empty;
}

public class TipoResiduoViewModel
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Reciclavel { get; set; } = "S";
    public string DestinacaoCorreta { get; set; } = string.Empty;
}

