using Microsoft.AspNetCore.Mvc;
using ControleDeGastos.Api.Services;
using ControleDeGastos.Api.DTOs;

namespace ControleDeGastos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaService _categoriaService;

        public CategoriasController(CategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var listarCategorias = await _categoriaService.ListarTodasAsync();
            return Ok(listarCategorias);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var buscarCategoriaId = await _categoriaService.BuscarPorIdAsync(id);

            if(buscarCategoriaId == null)
            {
                return NotFound();
            }

            return Ok(buscarCategoriaId);
        }

        [HttpGet("{id}/detalhes")]
        public async Task<IActionResult> ListarDetalhes(int id)
        {
            var buscarCategoria = await _categoriaService.DetalhesCategoriaAsync(id);

            if( buscarCategoria == null)
            {
                return NotFound(new { erro = "Detalhes não encontrado" });
            }

            return Ok(buscarCategoria);
        }

        [HttpPost]
        public async Task<IActionResult> Criar(CriarCategoriaDto dto)
        {
            try
            {
                var criarCategoria = await _categoriaService.CriarAsync(dto);
                return Created(string.Empty, criarCategoria);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
           
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarCategoria(int id, CriarCategoriaDto dto)
        {
            try
            {
                var atualizarCategoria = await _categoriaService.AtualizarAsync(id, dto);

                if(atualizarCategoria == null)
                {
                   return NotFound(new { erro = "Categoria não encontrada" });
                }

                return Ok(atualizarCategoria);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                var buscarCategoriaId = await _categoriaService.DeletarAsync(id);

                if(buscarCategoriaId == false)
                {
                    return NotFound(new { erro = "Categoria não encontrada" });
                }

                return NoContent();
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new {erro = ex.Message});
            }
        }
    }
}
