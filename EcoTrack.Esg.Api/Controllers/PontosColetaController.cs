using EcoTrack.Esg.Api.Models.Enums;
using EcoTrack.Esg.Api.Services;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.PontoColeta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Controllers;

/// <summary>
/// Gestão de Ecopontos Inteligentes de Coleta Seletiva e monitoramento de ocupação em tempo real.
/// </summary>
[ApiController]
[Route("api/pontos-coleta")]
public class PontosColetaController : ControllerBase
{
    private readonly IPontoColetaService _service;

    public PontosColetaController(IPontoColetaService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista os ecopontos de coleta seletiva com paginação, filtros por status e cálculo de ocupação (%).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedViewModel<PontoColetaViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedViewModel<PontoColetaViewModel>>> ListarTodos(
        [FromQuery] StatusPonto? status = null,
        [FromQuery] long? idTipoResiduo = null,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var result = await _service.ListarTodosAsync(status, idTipoResiduo, page, size);
        return Ok(result);
    }

    /// <summary>
    /// Obtém os detalhes e a capacidade atual de um ecoponto pelo ID.
    /// </summary>
    [HttpGet("{id:long}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PontoColetaViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PontoColetaViewModel>> BuscarPorId(long id)
    {
        var result = await _service.BuscarPorIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Cadastra um novo ecoponto de coleta seletiva (Endpoint crítico: Requer ADMIN ou OPERADOR).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "ADMIN,OPERADOR")]
    [ProducesResponseType(typeof(PontoColetaViewModel), StatusCodes.Status201Created)]
    public async Task<ActionResult<PontoColetaViewModel>> Criar([FromBody] PontoColetaCreateViewModel vm)
    {
        var created = await _service.CriarAsync(vm);
        return CreatedAtAction(nameof(BuscarPorId), new { id = created.Id }, created);
    }

    /// <summary>
    /// Atualiza configurações e limites de capacidade de um ecoponto (Requer ADMIN ou OPERADOR).
    /// </summary>
    [HttpPut("{id:long}")]
    [Authorize(Roles = "ADMIN,OPERADOR")]
    [ProducesResponseType(typeof(PontoColetaViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<PontoColetaViewModel>> Atualizar(long id, [FromBody] PontoColetaCreateViewModel vm)
    {
        var updated = await _service.AtualizarAsync(id, vm);
        return Ok(updated);
    }

    /// <summary>
    /// Altera o status operacional de um ecoponto (ATIVO, CHEIO, INATIVO) (Requer ADMIN ou OPERADOR).
    /// </summary>
    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "ADMIN,OPERADOR")]
    [ProducesResponseType(typeof(PontoColetaViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<PontoColetaViewModel>> AlterarStatus(long id, [FromBody] PontoColetaStatusViewModel vm)
    {
        var updated = await _service.AlterarStatusAsync(id, vm);
        return Ok(updated);
    }

    /// <summary>
    /// Exclui um ecoponto sem histórico vinculado (Endpoint crítico: Requer ADMIN).
    /// </summary>
    [HttpDelete("{id:long}")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Deletar(long id)
    {
        await _service.DeletarAsync(id);
        return NoContent();
    }
}

