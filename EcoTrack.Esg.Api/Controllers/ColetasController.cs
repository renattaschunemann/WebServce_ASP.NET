using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.Services;
using EcoTrack.Esg.Api.ViewModels.Coleta;
using EcoTrack.Esg.Api.ViewModels.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Controllers;

/// <summary>
/// Ciclo de Vida das Ordens de Coleta Seletiva: solicitação, execução e reativação automática de ecopontos.
/// </summary>
[ApiController]
[Route("api/coletas")]
public class ColetasController : ControllerBase
{
    private readonly IColetaService _service;

    public ColetasController(IColetaService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista as ordens de serviço de coleta seletiva com paginação e filtro por status.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedViewModel<ColetaViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedViewModel<ColetaViewModel>>> ListarTodas(
        [FromQuery] StatusColeta? status = null,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var result = await _service.ListarTodasAsync(status, page, size);
        return Ok(result);
    }

    /// <summary>
    /// Consulta detalhes de uma ordem de coleta pelo ID.
    /// </summary>
    [HttpGet("{id:long}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ColetaViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ColetaViewModel>> BuscarPorId(long id)
    {
        var result = await _service.BuscarPorIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Abre manualmente uma solicitação de coleta seletiva para um ecoponto.
    /// </summary>
    [HttpPost("solicitar")]
    [Authorize(Roles = "ADMIN,OPERADOR")]
    [ProducesResponseType(typeof(ColetaViewModel), StatusCodes.Status201Created)]
    public async Task<ActionResult<ColetaViewModel>> SolicitarColeta([FromBody] ColetaSolicitarViewModel vm)
    {
        var created = await _service.SolicitarColetaAsync(vm);
        return CreatedAtAction(nameof(BuscarPorId), new { id = created.Id }, created);
    }

    /// <summary>
    /// Conclui uma coleta seletiva, registra o peso recolhido, esvazia o contêiner e reativa o ecoponto (Requer ADMIN ou OPERADOR).
    /// </summary>
    [HttpPatch("{id:long}/concluir")]
    [Authorize(Roles = "ADMIN,OPERADOR")]
    [ProducesResponseType(typeof(ColetaViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ColetaViewModel>> ConcluirColeta(long id, [FromBody] ColetaConcluirViewModel? vm = null)
    {
        var concluded = await _service.ConcluirColetaAsync(id, vm);
        return Ok(concluded);
    }

    /// <summary>
    /// Cancela uma ordem de coleta pendente (Requer ADMIN ou OPERADOR).
    /// </summary>
    [HttpPatch("{id:long}/cancelar")]
    [Authorize(Roles = "ADMIN,OPERADOR")]
    [ProducesResponseType(typeof(ColetaViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ColetaViewModel>> CancelarColeta(long id)
    {
        var canceled = await _service.CancelarColetaAsync(id);
        return Ok(canceled);
    }
}

