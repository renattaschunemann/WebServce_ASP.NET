using EcoTrack.Esg.Api.Services;
using EcoTrack.Esg.Api.ViewModels.Common;
using EcoTrack.Esg.Api.ViewModels.Residuo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Controllers;

/// <summary>
/// Catálogo de Tipos de Resíduos, reciclabilidade e instruções de destinação sustentável.
/// </summary>
[ApiController]
[Route("api/tipos-residuos")]
public class TiposResiduosController : ControllerBase
{
    private readonly ITipoResiduoService _service;

    public TiposResiduosController(ITipoResiduoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista os tipos de resíduos cadastrados com suporte a paginação.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedViewModel<TipoResiduoViewModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedViewModel<TipoResiduoViewModel>>> ListarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var result = await _service.ListarTodosAsync(page, size);
        return Ok(result);
    }

    /// <summary>
    /// Consulta detalhes e recomendação de destinação correta de um resíduo pelo ID.
    /// </summary>
    [HttpGet("{id:long}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TipoResiduoViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TipoResiduoViewModel>> BuscarPorId(long id)
    {
        var result = await _service.BuscarPorIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Cadastra um novo tipo de resíduo no catálogo (Endpoint crítico: Requer perfil ADMIN).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(TipoResiduoViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TipoResiduoViewModel>> Criar([FromBody] TipoResiduoCreateViewModel vm)
    {
        var created = await _service.CriarAsync(vm);
        return CreatedAtAction(nameof(BuscarPorId), new { id = created.Id }, created);
    }

    /// <summary>
    /// Atualiza as diretrizes de um tipo de resíduo (Endpoint crítico: Requer perfil ADMIN).
    /// </summary>
    [HttpPut("{id:long}")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(TipoResiduoViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<TipoResiduoViewModel>> Atualizar(long id, [FromBody] TipoResiduoCreateViewModel vm)
    {
        var updated = await _service.AtualizarAsync(id, vm);
        return Ok(updated);
    }

    /// <summary>
    /// Remove um tipo de resíduo não utilizado (Endpoint crítico: Requer perfil ADMIN).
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

