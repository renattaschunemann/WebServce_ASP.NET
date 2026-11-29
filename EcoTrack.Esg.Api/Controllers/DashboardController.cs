using EcoTrack.Esg.Api.Services;
using EcoTrack.Esg.Api.ViewModels.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Controllers;

/// <summary>
/// Dashboard Executivo ESG com indicadores consolidados de reciclagem, taxa de conformidade e alertas.
/// </summary>
[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    /// <summary>
    /// Retorna os indicadores consolidados de sustentabilidade, reciclagem e conformidade ESG.
    /// </summary>
    [HttpGet("indicadores")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IndicadoresEsgViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<IndicadoresEsgViewModel>> ObterIndicadores()
    {
        var result = await _service.ObterIndicadoresAsync();
        return Ok(result);
    }
}

