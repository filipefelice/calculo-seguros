using CalculoSeguros.Application.DTOs;
using CalculoSeguros.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculoSeguros.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SegurosController : ControllerBase
{
    private readonly ISeguroAppService _seguroAppService;
    private readonly ISeguroCalculationService _calculationService;

    public SegurosController(ISeguroAppService seguroAppService, ISeguroCalculationService calculationService)
    {
        _seguroAppService = seguroAppService;
        _calculationService = calculationService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(SeguroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SeguroResponse>> Create([FromBody] CreateSeguroRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _seguroAppService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SeguroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SeguroResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var seguro = await _seguroAppService.GetByIdAsync(id, cancellationToken);
        return seguro == null ? NotFound() : Ok(seguro);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyList<SeguroResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SeguroResponse>>> Search(
        [FromQuery] string? cpf,
        [FromQuery] string? marcaModelo,
        CancellationToken cancellationToken)
    {
        var seguros = await _seguroAppService.SearchAsync(cpf, marcaModelo, cancellationToken);
        return Ok(seguros);
    }

    [HttpGet("calcular")]
    [ProducesResponseType(typeof(SeguroCalculationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<SeguroCalculationResult> Calcular([FromQuery] decimal valorVeiculo)
    {
        try
        {
            var result = _calculationService.Calculate(valorVeiculo);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("relatorio/medias")]
    [ProducesResponseType(typeof(RelatorioMediasResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<RelatorioMediasResponse>> RelatorioMedias(CancellationToken cancellationToken)
    {
        var relatorio = await _seguroAppService.GetRelatorioMediasAsync(cancellationToken);
        return Ok(relatorio);
    }
}
