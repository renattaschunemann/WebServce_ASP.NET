using AutoMapper;
using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Exceptions;
using EcoTrack.Esg.Api.Models;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Residuo;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Esg.Api.Services;

public interface ITipoResiduoService
{
    Task<PagedViewModel<TipoResiduoViewModel>> ListarTodosAsync(int page, int size);
    Task<TipoResiduoViewModel> BuscarPorIdAsync(long id);
    Task<TipoResiduoModel> BuscarEntidadePorIdAsync(long id);
    Task<TipoResiduoViewModel> CriarAsync(TipoResiduoCreateViewModel vm);
    Task<TipoResiduoViewModel> AtualizarAsync(long id, TipoResiduoCreateViewModel vm);
    Task DeletarAsync(long id);
}

public class TipoResiduoService : ITipoResiduoService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public TipoResiduoService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedViewModel<TipoResiduoViewModel>> ListarTodosAsync(int page, int size)
    {
        page = Math.Max(0, page);
        size = Math.Clamp(size, 1, 100);

        var query = _context.TiposResiduos.AsNoTracking().OrderBy(t => t.Id);
        var total = await query.CountAsync();
        var items = await query.Skip(page * size).Take(size).ToListAsync();

        var viewModels = _mapper.Map<IEnumerable<TipoResiduoViewModel>>(items);
        return PagedViewModel<TipoResiduoViewModel>.Create(viewModels, total, page, size);
    }

    public async Task<TipoResiduoViewModel> BuscarPorIdAsync(long id)
    {
        var entity = await _context.TiposResiduos.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        if (entity == null)
        {
            throw new ResourceNotFoundException($"Tipo de resíduo não encontrado com o ID: {id}");
        }
        return _mapper.Map<TipoResiduoViewModel>(entity);
    }

    public async Task<TipoResiduoModel> BuscarEntidadePorIdAsync(long id)
    {
        var entity = await _context.TiposResiduos.FirstOrDefaultAsync(t => t.Id == id);
        if (entity == null)
        {
            throw new ResourceNotFoundException($"Tipo de resíduo não encontrado com o ID: {id}");
        }
        return entity;
    }

    public async Task<TipoResiduoViewModel> CriarAsync(TipoResiduoCreateViewModel vm)
    {
        var nomeNorm = vm.Nome.Trim();
        var exists = await _context.TiposResiduos.AsNoTracking().AnyAsync(t => t.Nome.ToLower() == nomeNorm.ToLower());
        if (exists)
        {
            throw new BusinessRuleException($"Já existe um tipo de resíduo cadastrado com o nome: {nomeNorm}");
        }

        var entity = _mapper.Map<TipoResiduoModel>(vm);
        _context.TiposResiduos.Add(entity);
        await _context.SaveChangesAsync();

        return _mapper.Map<TipoResiduoViewModel>(entity);
    }

    public async Task<TipoResiduoViewModel> AtualizarAsync(long id, TipoResiduoCreateViewModel vm)
    {
        var entity = await BuscarEntidadePorIdAsync(id);
        var nomeNorm = vm.Nome.Trim();

        var duplicate = await _context.TiposResiduos
            .AsNoTracking()
            .AnyAsync(t => t.Id != id && t.Nome.ToLower() == nomeNorm.ToLower());
        if (duplicate)
        {
            throw new BusinessRuleException($"Já existe outro tipo de resíduo cadastrado com o nome: {nomeNorm}");
        }

        entity.Nome = nomeNorm;
        entity.Reciclavel = vm.Reciclavel.ToUpperInvariant();
        entity.DestinacaoCorreta = vm.DestinacaoCorreta.Trim();

        await _context.SaveChangesAsync();
        return _mapper.Map<TipoResiduoViewModel>(entity);
    }

    public async Task DeletarAsync(long id)
    {
        var entity = await BuscarEntidadePorIdAsync(id);
        var hasDependencias = await _context.PontosColeta.AsNoTracking().AnyAsync(p => p.IdTipoResiduo == id)
                           || await _context.Descartes.AsNoTracking().AnyAsync(d => d.IdTipoResiduo == id);

        if (hasDependencias)
        {
            throw new BusinessRuleException("Não é possível excluir este tipo de resíduo pois ele já está vinculado a pontos de coleta ou descartes.");
        }

        _context.TiposResiduos.Remove(entity);
        await _context.SaveChangesAsync();
    }
}

