using System.ComponentModel.DataAnnotations;

namespace EcoTrack.Esg.Api.ViewModels.Coleta;

public class ColetaSolicitarViewModel
{
    [Required(ErrorMessage = "O ID do ponto de coleta é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "O ID do ponto de coleta deve ser maior que zero.")]
    public long IdPonto { get; set; }
}

public class ColetaConcluirViewModel
{
    [Range(0.01, 100000.0, ErrorMessage = "A quantidade coletada deve ser maior que zero.")]
    public decimal? QuantidadeColetadaKg { get; set; }
}

public class ColetaViewModel
{
    public long Id { get; set; }
    public long IdPonto { get; set; }
    public string NomePonto { get; set; } = string.Empty;
    public DateTime DataSolicitacao { get; set; }
    public DateTime? DataColeta { get; set; }
    public decimal? QuantidadeColetadaKg { get; set; }
    public string Status { get; set; } = string.Empty;
}

