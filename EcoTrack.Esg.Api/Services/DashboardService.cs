using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.ViewModels.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Esg.Api.Services;

public interface IDashboardService
{
    Task<IndicadoresEsgViewModel> ObterIndicadoresAsync();
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IndicadoresEsgViewModel> ObterIndicadoresAsync()
    {
        long totalDescartes = await _context.Descartes.AsNoTracking().LongCountAsync();
        decimal totalKgDescartados = totalDescartes > 0
            ? await _context.Descartes.AsNoTracking().SumAsync(d => d.QuantidadeKg)
            : 0m;

        long descartesCorretos = await _context.Descartes.AsNoTracking().LongCountAsync(d => d.DescarteCorreto == "S");
        long descartesIncorretos = await _context.Descartes.AsNoTracking().LongCountAsync(d => d.DescarteCorreto == "N");

        decimal taxaConformidade = totalDescartes > 0
            ? Math.Round((decimal)descartesCorretos * 100m / totalDescartes, 2)
            : 0m;

        long totalColetasRealizadas = await _context.Coletas.AsNoTracking().LongCountAsync(c => c.Status == StatusColeta.REALIZADA);
        decimal totalKgColetados = totalColetasRealizadas > 0
            ? await _context.Coletas
                .AsNoTracking()
                .Where(c => c.Status == StatusColeta.REALIZADA && c.QuantidadeColetadaKg != null)
                .SumAsync(c => c.QuantidadeColetadaKg ?? 0m)
            : 0m;

        long pontosAtivos = await _context.PontosColeta.AsNoTracking().LongCountAsync(p => p.Status == StatusPonto.ATIVO);
        long pontosCheios = await _context.PontosColeta.AsNoTracking().LongCountAsync(p => p.Status == StatusPonto.CHEIO);
        long notificacoesPendentes = await _context.Notificacoes.AsNoTracking().LongCountAsync(n => n.StatusEnvio == StatusNotificacao.PENDENTE);

        return new IndicadoresEsgViewModel
        {
            TotalDescartes = totalDescartes,
            TotalKgDescartados = totalKgDescartados,
            TotalDescartesCorretos = descartesCorretos,
            TotalDescartesIncorretos = descartesIncorretos,
            TaxaConformidadePercentual = taxaConformidade,
            TotalColetasRealizadas = totalColetasRealizadas,
            TotalKgColetados = totalKgColetados,
            PontosAtivos = pontosAtivos,
            PontosCheios = pontosCheios,
            NotificacoesPendentes = notificacoesPendentes
        };
    }
}

