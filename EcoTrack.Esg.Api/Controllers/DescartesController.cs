using EcoTrack.Esg.Api.Services;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Descarte;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Controllers;

/// <summary>
/// Registro de Descartes com validação de conformidade ambiental, feedback educativo e gatilho automático de coleta seletiva.
/// </summary>
[ApiController]
[Route("api/descartes")]
public class DescartesController : ControllerBase
{
    private readonly IDescarteService _service;

    public DescartesController(IDescarteService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista o histórico paginado de descartes realizados, com filtros por ponto ou conformidade ('S'/'N').
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedViewModel<DescarteViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedViewModel<DescarteViewModel>>> ListarTodos(
        [FromQuery] long? idPonto = null,
        [FromQuery] string? correto = null,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var result = await _service.ListarTodosAsync(idPonto, correto, page, size);
        return Ok(result);
    }

    /// <summary>
    /// Consulta detalhes de um registro de descarte específico pelo ID.
    /// </summary>
    [HttpGet("{id:long}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DescarteViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DescarteViewModel>> BuscarPorId(long id)
    {
        var result = await _service.BuscarPorIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Registra um descarte no ecoponto, valida conformidade ESG, atualiza volume e aciona coleta automática ao atingir o limite.
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DescarteViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<DescarteViewModel>> RegistrarDescarte([FromBody] DescarteCreateViewModel vm)
    {
        var created = await _service.RegistrarDescarteAsync(vm);
        return CreatedAtAction(nameof(BuscarPorId), new { id = created.Id }, created);
    }
}

