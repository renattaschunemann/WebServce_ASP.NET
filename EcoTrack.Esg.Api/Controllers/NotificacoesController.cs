using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.Services;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Notificacao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Controllers;

/// <summary>
/// Central de Notificações e Fila de Alertas Ambientais / Educativos gerados pelas automações ESG.
/// </summary>
[ApiController]
[Route("api/notificacoes")]
public class NotificacoesController : ControllerBase
{
    private readonly INotificacaoService _service;

    public NotificacoesController(INotificacaoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todas as notificações e alertas com paginação e filtros por status ou ecoponto.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedViewModel<NotificacaoViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedViewModel<NotificacaoViewModel>>> ListarTodas(
        [FromQuery] StatusNotificacao? statusEnvio = null,
        [FromQuery] long? idPonto = null,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var result = await _service.ListarTodasAsync(statusEnvio, idPonto, page, size);
        return Ok(result);
    }

    /// <summary>
    /// Lista a fila paginada de notificações pendentes de envio.
    /// </summary>
    [HttpGet("pendentes")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedViewModel<NotificacaoViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedViewModel<NotificacaoViewModel>>> ListarPendentes(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var result = await _service.ListarPendentesAsync(page, size);
        return Ok(result);
    }

    /// <summary>
    /// Marca uma notificação pendente como ENVIADO (Requer ADMIN ou OPERADOR).
    /// </summary>
    [HttpPatch("{id:long}/marcar-enviada")]
    [Authorize(Roles = "ADMIN,OPERADOR")]
    [ProducesResponseType(typeof(NotificacaoViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<NotificacaoViewModel>> MarcarComoEnviada(long id)
    {
        var updated = await _service.MarcarComoEnviadaAsync(id);
        return Ok(updated);
    }
}

