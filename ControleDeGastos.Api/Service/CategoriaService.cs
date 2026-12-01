using ControleDeGastos.Api.Data;
using ControleDeGastos.Api.DTOs;
using ControleDeGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleDeGastos.Api.Service
{
    public class CategoriaService
    {
        private readonly AppDbContext _context;

        public CategoriaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoriaRespostaDto>> ListarTodasAsync()
        {
            var categorias = await _context.Categorias.ToListAsync();
            var resultado = new List<CategoriaRespostaDto>();

            foreach (var categoria in categorias)
            {
                resultado.Add(new CategoriaRespostaDto
                {
                    Id = categoria.Id,
                    Nome = categoria.Nome
                });
            }

            return resultado;
        }

        public async Task<CategoriaRespostaDto?> BuscarPorIdAsync(int id)
        {
            var buscaPorId = await _context.Categorias.FindAsync(id);

            if(buscaPorId == null)
            {
                return null;
            }

            return new CategoriaRespostaDto
            {
                Id = buscaPorId.Id,
                Nome = buscaPorId.Nome
            };
        }

        public async Task<CategoriaRespostaDto> CriarAsync(CriarCategoriaDto dto)
        {
            if(string.IsNullOrWhiteSpace(dto.Nome))
            {
                throw new ArgumentException("A descrição da categoria é obrigatória");
            }

            var novaCategoria = new Categoria
            {
                Nome = dto.Nome
            };

            _context.Categorias.Add(novaCategoria);
            await _context.SaveChangesAsync();

            return new CategoriaRespostaDto
            {
                Nome = novaCategoria.Nome
            };
        }
    }
}
