using ControleDeGastos.Api.Data;
using ControleDeGastos.Api.DTOs;
using ControleDeGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleDeGastos.Api.Services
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
                Id = novaCategoria.Id,
                Nome = novaCategoria.Nome
            };
        }

        public async Task<CategoriaRespostaDto?> AtualizarAsync(int id, CriarCategoriaDto dto)
        {
            var buscarCategoriaId = await _context.Categorias.FindAsync(id);

            if(buscarCategoriaId == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(dto.Nome))
            {
                throw new ArgumentException("O nome da categoria é obrigatório.");
            }

            buscarCategoriaId.Nome = dto.Nome;

            await _context.SaveChangesAsync();

            return new CategoriaRespostaDto
            {
                Id = buscarCategoriaId.Id,
                Nome = buscarCategoriaId.Nome
            };
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var buscarPorId = await _context.Categorias.FindAsync(id);

            if(buscarPorId == null)
            {
                return false;
            }

            var temDespesas = await _context.Despesas.AnyAsync(d => d.CategoriaId == id); // VERIFICA SE TEM ALGUMA DESPESA

            if(temDespesas == true)
            {
                throw new ArgumentException("Não é possível excluir uma categoria que possui despesas vinculadas.");
            }

            _context.Remove(buscarPorId);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<CategoriaDetalheDto?> DetalhesCategoriaAsync(int id)
        {
            var buscarCategoria = await _context.Categorias
                .Include(d => d.Despesas)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (buscarCategoria == null)
            {
                return null;
            }

            var totalGasto = buscarCategoria.Despesas.Sum(d => d.Valor);
            int quantidadeDespesas = buscarCategoria.Despesas.Count();

            var listaDetalhes = new List<DespesaRespostaDto>();

            foreach(var despesa in buscarCategoria.Despesas)
            {
                listaDetalhes.Add(new DespesaRespostaDto
                {
                    Id = despesa.Id,
                    Descricao = despesa.Descricao,
                    Valor = despesa.Valor,
                    Data = despesa.Data,
                    CategoriaId = despesa.CategoriaId,
                    CategoriaNome = buscarCategoria.Nome

                });
            }

            listaDetalhes = listaDetalhes.OrderByDescending(d => d.Data).ToList();

            return new CategoriaDetalheDto
            {
                Id = id,
                Nome = buscarCategoria.Nome,
                TotalGasto = totalGasto,
                QuantidadeDespesas = quantidadeDespesas,
                Despesas = listaDetalhes
            };
        }
    }
}
