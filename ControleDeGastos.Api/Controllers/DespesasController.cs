using ControleDeGastos.Api.DTOs;
using ControleDeGastos.Api.Services;

using Microsoft.AspNetCore.Mvc;

namespace ControleDeGastos.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DespesasController : ControllerBase
{
    private readonly DespesaService _despesaService;

    // Sem "new"! O .NET injeta o Service pronto (já com o AppDbContext dentro)
    public DespesasController(DespesaService despesaService)
    {
        _despesaService = despesaService;
    }

    [HttpGet]
    public async Task<IActionResult> BuscarDespesas(int? categoriaId, int? mes, int? ano, string? descricao, decimal? valorMin, decimal? valorMax, int pagina = 1,  int tamanhoPagina = 10)
    {
        var despesas = await _despesaService.ListarTodasAsync(categoriaId, mes, ano, descricao, valorMin, valorMax, pagina, tamanhoPagina);
        return Ok(despesas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var buscarDespesasId = await _despesaService.BuscarPorIdAsync(id);

        if(buscarDespesasId == null)
        {
            return NotFound(new { erro = "Despesa não encontrada." });
        }

        return Ok(buscarDespesasId);
    }

    [HttpGet("resumo")]
    public async Task<IActionResult> ObterResumo(int? mes, int? ano)
    {
        var resumo = await _despesaService.ObterResumoAsync(mes, ano);
        return Ok(resumo);
    }

    [HttpGet("resumo-anual")]
    public async Task<IActionResult> ObterResumoAnual(int ano)
    {
        var resumoAnual = await _despesaService.ObterResumoAnualAsync(ano);
        return Ok(resumoAnual);
    }

    [HttpGet("totais-por-ano")]
    public async Task<IActionResult> ObterTotaisPorAno()
    {
        var resumoPorAno = await _despesaService.TotaisPorAnoAsync();

        return Ok(resumoPorAno);
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarDespesas(CriarDespesaDto dto)
    {
        try
        {
            var despesaCriada = await _despesaService.CriarAsync(dto);
            return Created(string.Empty, despesaCriada);
        }
        catch (ArgumentException ex)
        {
            // Status 400 (Bad Request): devolve a mensagem de erro clara para quem chamou
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> AtualizarDespesa(int id, CriarDespesaDto dto)
    {
        try
        {
            var despesaAtualizada = await _despesaService.AtualizarAsync(id, dto);

            if(despesaAtualizada == null)
            {
                return NotFound(new { erro = "Despesa não encontrada." });
            }

            return Ok(despesaAtualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarDespesa(int id)
    {
        var buscarDespesaId = await _despesaService.DeletarAsync(id);

        if(buscarDespesaId == false)
        {
            return NotFound(new { erro = "Despesa não encontrada." });
        }

        return NoContent();
    }
}