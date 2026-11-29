using AutoMapper;
using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Exceptions;
using EcoTrack.Esg.Api.Models;
using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Descarte;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Esg.Api.Services;

public interface IDescarteService
{
    Task<PagedViewModel<DescarteViewModel>> ListarTodosAsync(long? idPonto, string? correto, int page, int size);
    Task<DescarteViewModel> BuscarPorIdAsync(long id);
    Task<DescarteViewModel> RegistrarDescarteAsync(DescarteCreateViewModel vm);
}

public class DescarteService : IDescarteService
{
    private readonly AppDbContext _context;
    private readonly IPontoColetaService _pontoColetaService;
    private readonly ITipoResiduoService _tipoResiduoService;
    private readonly IMapper _mapper;

    public DescarteService(
        AppDbContext context,
        IPontoColetaService pontoColetaService,
        ITipoResiduoService tipoResiduoService,
        IMapper mapper)
    {
        _context = context;
        _pontoColetaService = pontoColetaService;
        _tipoResiduoService = tipoResiduoService;
        _mapper = mapper;
    }

    public async Task<PagedViewModel<DescarteViewModel>> ListarTodosAsync(long? idPonto, string? correto, int page, int size)
    {
        page = Math.Max(0, page);
        size = Math.Clamp(size, 1, 100);

        var query = _context.Descartes
            .Include(d => d.PontoColeta)
            .Include(d => d.TipoResiduo)
            .AsNoTracking()
            .AsQueryable();

        if (idPonto.HasValue)
        {
            query = query.Where(d => d.IdPonto == idPonto.Value);
        }

        if (!string.IsNullOrWhiteSpace(correto))
        {
            var flag = correto.Trim().ToUpperInvariant();
            query = query.Where(d => d.DescarteCorreto == flag);
        }

        query = query.OrderByDescending(d => d.DataDescarte).ThenByDescending(d => d.Id);
        var total = await query.CountAsync();
        var items = await query.Skip(page * size).Take(size).ToListAsync();

        var viewModels = _mapper.Map<IEnumerable<DescarteViewModel>>(items);
        return PagedViewModel<DescarteViewModel>.Create(viewModels, total, page, size);
    }

    public async Task<DescarteViewModel> BuscarPorIdAsync(long id)
    {
        var descarte = await _context.Descartes
            .Include(d => d.PontoColeta)
            .Include(d => d.TipoResiduo)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (descarte == null)
        {
            throw new ResourceNotFoundException($"Registro de descarte não encontrado com o ID: {id}");
        }

        return _mapper.Map<DescarteViewModel>(descarte);
    }

    /// <summary>
    /// Registra um novo descarte executando as automações ESG:
    /// 1. Classificação do descarte e orientação educativa sobre a destinação correta.
    /// 2. Atualização incremental do volume acumulado no ecoponto.
    /// 3. Alerta de limite atingido, bloqueio do ecoponto como CHEIO e solicitação automática de coleta.
    /// </summary>
    public async Task<DescarteViewModel> RegistrarDescarteAsync(DescarteCreateViewModel vm)
    {
        var ponto = await _pontoColetaService.BuscarEntidadePorIdAsync(vm.IdPonto);

        if (ponto.Status == StatusPonto.INATIVO)
        {
            throw new BusinessRuleException($"O ponto de coleta '{ponto.Nome}' está INATIVO para manutenção.");
        }

        var tipoDescartado = await _tipoResiduoService.BuscarEntidadePorIdAsync(vm.IdTipoResiduo);

        bool tipoCorreto = ponto.IdTipoResiduo == tipoDescartado.Id;
        string descarteCorreto = tipoCorreto ? "S" : "N";

        var descarte = new DescarteModel
        {
            IdPonto = ponto.Id,
            PontoColeta = ponto,
            IdTipoResiduo = tipoDescartado.Id,
            TipoResiduo = tipoDescartado,
            QuantidadeKg = vm.QuantidadeKg,
            DataDescarte = DateTime.UtcNow,
            DescarteCorreto = descarteCorreto
        };

        _context.Descartes.Add(descarte);
        await _context.SaveChangesAsync();

        string? orientacaoEducativa = null;
        if (!tipoCorreto)
        {
            orientacaoEducativa = $"Atenção: Você descartou '{tipoDescartado.Nome}' em um ponto destinado a '{ponto.TipoResiduo?.Nome}'. " +
                                  $"Destinação correta recomendada: {tipoDescartado.DestinacaoCorreta}";

            var notifIncorreta = new NotificacaoModel
            {
                IdPonto = ponto.Id,
                IdDescarte = descarte.Id,
                TipoNotificacao = TipoNotificacao.DESTINACAO_INCORRETA,
                Mensagem = orientacaoEducativa,
                DataCriacao = DateTime.UtcNow,
                StatusEnvio = StatusNotificacao.PENDENTE
            };
            _context.Notificacoes.Add(notifIncorreta);
        }

        decimal novoVolume = ponto.VolumeAtualKg + vm.QuantidadeKg;
        ponto.VolumeAtualKg = novoVolume;

        bool limiteAtingido = false;
        if (novoVolume >= ponto.LimiteAlertaKg && ponto.Status == StatusPonto.ATIVO)
        {
            ponto.Status = StatusPonto.CHEIO;
            limiteAtingido = true;

            bool jaTemColetaPendente = await _context.Coletas
                .AsNoTracking()
                .AnyAsync(c => c.IdPonto == ponto.Id && c.Status == StatusColeta.SOLICITADA);

            if (!jaTemColetaPendente)
            {
                var novaColeta = new ColetaModel
                {
                    IdPonto = ponto.Id,
                    DataSolicitacao = DateTime.UtcNow,
                    Status = StatusColeta.SOLICITADA
                };
                _context.Coletas.Add(novaColeta);
            }

            string msgLimite = $"Alerta Automático: O ponto '{ponto.Nome}' atingiu {novoVolume:F2} kg " +
                               $"(limite de alerta: {ponto.LimiteAlertaKg:F2} kg). " +
                               "Ponto marcado como CHEIO e coleta seletiva solicitada automaticamente.";

            var notifLimite = new NotificacaoModel
            {
                IdPonto = ponto.Id,
                IdDescarte = descarte.Id,
                TipoNotificacao = TipoNotificacao.LIMITE_ATINGIDO,
                Mensagem = msgLimite,
                DataCriacao = DateTime.UtcNow,
                StatusEnvio = StatusNotificacao.PENDENTE
            };
            _context.Notificacoes.Add(notifLimite);
        }

        await _context.SaveChangesAsync();

        var responseVm = _mapper.Map<DescarteViewModel>(descarte);
        responseVm.MensagemOrientacao = orientacaoEducativa;
        responseVm.AlertaLimiteAtingido = limiteAtingido;

        return responseVm;
    }
}

