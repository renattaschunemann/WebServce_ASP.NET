namespace EcoTrack.Esg.Api.ViewModels.Dashboard;

public class IndicadoresEsgViewModel
{
    public long TotalDescartes { get; set; }
    public decimal TotalKgDescartados { get; set; }
    public long TotalDescartesCorretos { get; set; }
    public long TotalDescartesIncorretos { get; set; }
    public decimal TaxaConformidadePercentual { get; set; }
    public long TotalColetasRealizadas { get; set; }
    public decimal TotalKgColetados { get; set; }
    public long PontosAtivos { get; set; }
    public long PontosCheios { get; set; }
    public long NotificacoesPendentes { get; set; }
}

