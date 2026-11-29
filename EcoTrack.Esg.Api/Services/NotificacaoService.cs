using AutoMapper;
using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Exceptions;
using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Notificacao;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Esg.Api.Services;

public interface INotificacaoService
{
    Task<PagedViewModel<NotificacaoViewModel>> ListarTodasAsync(StatusNotificacao? statusEnvio, long? idPonto, int page, int size);
    Task<PagedViewModel<NotificacaoViewModel>> ListarPendentesAsync(int page, int size);
    Task<NotificacaoViewModel> MarcarComoEnviadaAsync(long id);
}

public class NotificacaoService : INotificacaoService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public NotificacaoService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedViewModel<NotificacaoViewModel>> ListarTodasAsync(StatusNotificacao? statusEnvio, long? idPonto, int page, int size)
    {
        page = Math.Max(0, page);
        size = Math.Clamp(size, 1, 100);

        var query = _context.Notificacoes
            .Include(n => n.PontoColeta)
            .AsNoTracking()
            .AsQueryable();

        if (statusEnvio.HasValue)
        {
            query = query.Where(n => n.StatusEnvio == statusEnvio.Value);
        }

        if (idPonto.HasValue)
        {
            query = query.Where(n => n.IdPonto == idPonto.Value);
        }

        query = query.OrderByDescending(n => n.DataCriacao).ThenByDescending(n => n.Id);
        var total = await query.CountAsync();
        var items = await query.Skip(page * size).Take(size).ToListAsync();

        var viewModels = _mapper.Map<IEnumerable<NotificacaoViewModel>>(items);
        return PagedViewModel<NotificacaoViewModel>.Create(viewModels, total, page, size);
    }

    public Task<PagedViewModel<NotificacaoViewModel>> ListarPendentesAsync(int page, int size)
    {
        return ListarTodasAsync(StatusNotificacao.PENDENTE, null, page, size);
    }

    public async Task<NotificacaoViewModel> MarcarComoEnviadaAsync(long id)
    {
        var notif = await _context.Notificacoes
            .Include(n => n.PontoColeta)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notif == null)
        {
            throw new ResourceNotFoundException($"Notificação não encontrada com o ID: {id}");
        }

        notif.StatusEnvio = StatusNotificacao.ENVIADO;
        await _context.SaveChangesAsync();

        return _mapper.Map<NotificacaoViewModel>(notif);
    }
}

