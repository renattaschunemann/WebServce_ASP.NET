using System.ComponentModel.DataAnnotations;
using EcoTrack.Esg.Api.Models.Enums;

namespace EcoTrack.Esg.Api.ViewModels.PontoColeta;

public class PontoColetaCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "O ID do tipo de resíduo é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "O ID do tipo de resíduo deve ser maior que zero.")]
    public long IdTipoResiduo { get; set; }

    [Required(ErrorMessage = "O nome do ecoponto é obrigatório.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 80 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A localização do ecoponto é obrigatória.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "A localização deve ter entre 5 e 150 caracteres.")]
    public string Localizacao { get; set; } = string.Empty;

    [Required(ErrorMessage = "A capacidade máxima em kg é obrigatória.")]
    [Range(1.0, 100000.0, ErrorMessage = "A capacidade deve ser maior que zero.")]
    public decimal CapacidadeKg { get; set; }

    [Required(ErrorMessage = "O limite de alerta em kg é obrigatório.")]
    [Range(0.5, 100000.0, ErrorMessage = "O limite de alerta deve ser maior que zero.")]
    public decimal LimiteAlertaKg { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (LimiteAlertaKg > CapacidadeKg)
        {
            yield return new ValidationResult(
                $"O limite de alerta ({LimiteAlertaKg} kg) não pode ser superior à capacidade máxima do contêiner ({CapacidadeKg} kg).",
                new[] { nameof(LimiteAlertaKg), nameof(CapacidadeKg) });
        }
    }
}

public class PontoColetaStatusViewModel
{
    [Required(ErrorMessage = "O novo status operacional é obrigatório.")]
    public StatusPonto Status { get; set; }
}

public class PontoColetaViewModel
{
    public long Id { get; set; }
    public long IdTipoResiduo { get; set; }
    public string NomeTipoResiduo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Localizacao { get; set; } = string.Empty;
    public decimal CapacidadeKg { get; set; }
    public decimal LimiteAlertaKg { get; set; }
    public decimal VolumeAtualKg { get; set; }
    public decimal PercentualOcupacao { get; set; }
    public string Status { get; set; } = string.Empty;
}

