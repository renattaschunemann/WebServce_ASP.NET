using AutoMapper;
using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Exceptions;
using EcoTrack.Esg.Api.Models;
using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.ViewModels.Coleta;
using EcoTrack.Esg.Api.ViewModels.Common;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Esg.Api.Services;

public interface IColetaService
{
    Task<PagedViewModel<ColetaViewModel>> ListarTodasAsync(StatusColeta? status, int page, int size);
    Task<ColetaViewModel> BuscarPorIdAsync(long id);
    Task<ColetaViewModel> SolicitarColetaAsync(ColetaSolicitarViewModel vm);
    Task<ColetaViewModel> ConcluirColetaAsync(long idColeta, ColetaConcluirViewModel? vm);
    Task<ColetaViewModel> CancelarColetaAsync(long idColeta);
}

public class ColetaService : IColetaService
{
    private readonly AppDbContext _context;
    private readonly IPontoColetaService _pontoColetaService;
    private readonly IMapper _mapper;

    public ColetaService(AppDbContext context, IPontoColetaService pontoColetaService, IMapper mapper)
    {
        _context = context;
        _pontoColetaService = pontoColetaService;
        _mapper = mapper;
    }

    public async Task<PagedViewModel<ColetaViewModel>> ListarTodasAsync(StatusColeta? status, int page, int size)
    {
        page = Math.Max(0, page);
        size = Math.Clamp(size, 1, 100);

        var query = _context.Coletas
            .Include(c => c.PontoColeta)
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        query = query.OrderByDescending(c => c.DataSolicitacao).ThenByDescending(c => c.Id);
        var total = await query.CountAsync();
        var items = await query.Skip(page * size).Take(size).ToListAsync();

        var viewModels = _mapper.Map<IEnumerable<ColetaViewModel>>(items);
        return PagedViewModel<ColetaViewModel>.Create(viewModels, total, page, size);
    }

    public async Task<ColetaViewModel> BuscarPorIdAsync(long id)
    {
        var coleta = await _context.Coletas
            .Include(c => c.PontoColeta)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (coleta == null)
        {
            throw new ResourceNotFoundException($"Ordem de coleta não encontrada com o ID: {id}");
        }

        return _mapper.Map<ColetaViewModel>(coleta);
    }

    public async Task<ColetaViewModel> SolicitarColetaAsync(ColetaSolicitarViewModel vm)
    {
        var ponto = await _pontoColetaService.BuscarEntidadePorIdAsync(vm.IdPonto);

        bool jaExiste = await _context.Coletas
            .AsNoTracking()
            .AnyAsync(c => c.IdPonto == ponto.Id && c.Status == StatusColeta.SOLICITADA);

        if (jaExiste)
        {
            throw new BusinessRuleException($"Já existe uma coleta SOLICITADA e em andamento para o ponto '{ponto.Nome}'.");
        }

        var novaColeta = new ColetaModel
        {
            IdPonto = ponto.Id,
            PontoColeta = ponto,
            DataSolicitacao = DateTime.UtcNow,
            Status = StatusColeta.SOLICITADA
        };

        _context.Coletas.Add(novaColeta);
        await _context.SaveChangesAsync();

        return _mapper.Map<ColetaViewModel>(novaColeta);
    }

    /// <summary>
    /// Encerramento da coleta e reativação sustentável do ecoponto:
    /// Atualiza o status da coleta para REALIZADA, zera o volume acumulado,
    /// reativa o ecoponto para ATIVO e emite notificação de conclusão.
    /// </summary>
    public async Task<ColetaViewModel> ConcluirColetaAsync(long idColeta, ColetaConcluirViewModel? vm)
    {
        var coleta = await _context.Coletas
            .Include(c => c.PontoColeta)
            .FirstOrDefaultAsync(c => c.Id == idColeta);

        if (coleta == null)
        {
            throw new ResourceNotFoundException($"Ordem de coleta não encontrada com o ID: {idColeta}");
        }

        if (coleta.Status != StatusColeta.SOLICITADA)
        {
            throw new BusinessRuleException($"Apenas coletas com status 'SOLICITADA' podem ser concluídas. Status atual: {coleta.Status}");
        }

        var ponto = coleta.PontoColeta ?? await _pontoColetaService.BuscarEntidadePorIdAsync(coleta.IdPonto);
        decimal volumeColetado = vm?.QuantidadeColetadaKg ?? ponto.VolumeAtualKg;

        coleta.Status = StatusColeta.REALIZADA;
        coleta.DataColeta = DateTime.UtcNow;
        coleta.QuantidadeColetadaKg = volumeColetado;

        ponto.VolumeAtualKg = 0m;
        ponto.Status = StatusPonto.ATIVO;

        string msgConclusao = $"Coleta realizada com sucesso no ponto '{ponto.Nome}'. " +
                              $"Volume total recolhido para destinação sustentável: {volumeColetado:F2} kg. " +
                              "Contêiner limpo e reativado.";

        var notifConclusao = new NotificacaoModel
        {
            IdPonto = ponto.Id,
            TipoNotificacao = TipoNotificacao.COLETA_REALIZADA,
            Mensagem = msgConclusao,
            DataCriacao = DateTime.UtcNow,
            StatusEnvio = StatusNotificacao.PENDENTE
        };

        _context.Notificacoes.Add(notifConclusao);
        await _context.SaveChangesAsync();

        return _mapper.Map<ColetaViewModel>(coleta);
    }

    public async Task<ColetaViewModel> CancelarColetaAsync(long idColeta)
    {
        var coleta = await _context.Coletas
            .Include(c => c.PontoColeta)
            .FirstOrDefaultAsync(c => c.Id == idColeta);

        if (coleta == null)
        {
            throw new ResourceNotFoundException($"Ordem de coleta não encontrada com o ID: {idColeta}");
        }

        if (coleta.Status != StatusColeta.SOLICITADA)
        {
            throw new BusinessRuleException("Apenas coletas com status 'SOLICITADA' podem ser canceladas.");
        }

        coleta.Status = StatusColeta.CANCELADA;
        await _context.SaveChangesAsync();

        return _mapper.Map<ColetaViewModel>(coleta);
    }
}

