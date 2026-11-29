using AutoMapper;
using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Exceptions;
using EcoTrack.Esg.Api.Models;
using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.PontoColeta;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Esg.Api.Services;

public interface IPontoColetaService
{
    Task<PagedViewModel<PontoColetaViewModel>> ListarTodosAsync(StatusPonto? status, long? idTipoResiduo, int page, int size);
    Task<PontoColetaViewModel> BuscarPorIdAsync(long id);
    Task<PontoColetaModel> BuscarEntidadePorIdAsync(long id);
    Task<PontoColetaViewModel> CriarAsync(PontoColetaCreateViewModel vm);
    Task<PontoColetaViewModel> AtualizarAsync(long id, PontoColetaCreateViewModel vm);
    Task<PontoColetaViewModel> AlterarStatusAsync(long id, PontoColetaStatusViewModel vm);
    Task DeletarAsync(long id);
}

public class PontoColetaService : IPontoColetaService
{
    private readonly AppDbContext _context;
    private readonly ITipoResiduoService _tipoResiduoService;
    private readonly IMapper _mapper;

    public PontoColetaService(AppDbContext context, ITipoResiduoService tipoResiduoService, IMapper mapper)
    {
        _context = context;
        _tipoResiduoService = tipoResiduoService;
        _mapper = mapper;
    }

    public async Task<PagedViewModel<PontoColetaViewModel>> ListarTodosAsync(StatusPonto? status, long? idTipoResiduo, int page, int size)
    {
        page = Math.Max(0, page);
        size = Math.Clamp(size, 1, 100);

        var query = _context.PontosColeta
            .Include(p => p.TipoResiduo)
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        if (idTipoResiduo.HasValue)
        {
            query = query.Where(p => p.IdTipoResiduo == idTipoResiduo.Value);
        }

        query = query.OrderBy(p => p.Id);
        var total = await query.CountAsync();
        var items = await query.Skip(page * size).Take(size).ToListAsync();

        var viewModels = _mapper.Map<IEnumerable<PontoColetaViewModel>>(items);
        return PagedViewModel<PontoColetaViewModel>.Create(viewModels, total, page, size);
    }

    public async Task<PontoColetaViewModel> BuscarPorIdAsync(long id)
    {
        var entity = await _context.PontosColeta
            .Include(p => p.TipoResiduo)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (entity == null)
        {
            throw new ResourceNotFoundException($"Ponto de coleta não encontrado com o ID: {id}");
        }
        return _mapper.Map<PontoColetaViewModel>(entity);
    }

    public async Task<PontoColetaModel> BuscarEntidadePorIdAsync(long id)
    {
        var entity = await _context.PontosColeta
            .Include(p => p.TipoResiduo)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (entity == null)
        {
            throw new ResourceNotFoundException($"Ponto de coleta não encontrado com o ID: {id}");
        }
        return entity;
    }

    public async Task<PontoColetaViewModel> CriarAsync(PontoColetaCreateViewModel vm)
    {
        ValidarLimites(vm.CapacidadeKg, vm.LimiteAlertaKg);
        var tipoResiduo = await _tipoResiduoService.BuscarEntidadePorIdAsync(vm.IdTipoResiduo);

        var ponto = new PontoColetaModel
        {
            IdTipoResiduo = tipoResiduo.Id,
            TipoResiduo = tipoResiduo,
            Nome = vm.Nome.Trim(),
            Localizacao = vm.Localizacao.Trim(),
            CapacidadeKg = vm.CapacidadeKg,
            LimiteAlertaKg = vm.LimiteAlertaKg,
            VolumeAtualKg = 0m,
            Status = StatusPonto.ATIVO
        };

        _context.PontosColeta.Add(ponto);
        await _context.SaveChangesAsync();

        return _mapper.Map<PontoColetaViewModel>(ponto);
    }

    public async Task<PontoColetaViewModel> AtualizarAsync(long id, PontoColetaCreateViewModel vm)
    {
        ValidarLimites(vm.CapacidadeKg, vm.LimiteAlertaKg);
        var ponto = await BuscarEntidadePorIdAsync(id);
        var tipoResiduo = await _tipoResiduoService.BuscarEntidadePorIdAsync(vm.IdTipoResiduo);

        ponto.IdTipoResiduo = tipoResiduo.Id;
        ponto.TipoResiduo = tipoResiduo;
        ponto.Nome = vm.Nome.Trim();
        ponto.Localizacao = vm.Localizacao.Trim();
        ponto.CapacidadeKg = vm.CapacidadeKg;
        ponto.LimiteAlertaKg = vm.LimiteAlertaKg;

        await _context.SaveChangesAsync();
        return _mapper.Map<PontoColetaViewModel>(ponto);
    }

    public async Task<PontoColetaViewModel> AlterarStatusAsync(long id, PontoColetaStatusViewModel vm)
    {
        var ponto = await BuscarEntidadePorIdAsync(id);
        ponto.Status = vm.Status;
        await _context.SaveChangesAsync();
        return _mapper.Map<PontoColetaViewModel>(ponto);
    }

    public async Task DeletarAsync(long id)
    {
        var ponto = await BuscarEntidadePorIdAsync(id);
        var hasDependencias = await _context.Descartes.AsNoTracking().AnyAsync(d => d.IdPonto == id)
                           || await _context.Coletas.AsNoTracking().AnyAsync(c => c.IdPonto == id);

        if (hasDependencias)
        {
            throw new BusinessRuleException("Não é possível excluir o ponto de coleta pois há descartes ou coletas vinculadas a ele.");
        }

        _context.PontosColeta.Remove(ponto);
        await _context.SaveChangesAsync();
    }

    private static void ValidarLimites(decimal capacidade, decimal limiteAlerta)
    {
        if (limiteAlerta > capacidade)
        {
            throw new BusinessRuleException($"O limite de alerta ({limiteAlerta} kg) não pode ser superior à capacidade máxima do contêiner ({capacidade} kg).");
        }
    }
}

