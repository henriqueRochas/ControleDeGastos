using ControleDeGastos.Api.Data;
using ControleDeGastos.Api.DTOs;
using ControleDeGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleDeGastos.Api.Services
{

    public class DespesaService
    {
        private readonly AppDbContext _context;

        // O .NET entrega o AppDbContext aqui automaticamente
        public DespesaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DespesaRespostaDto>> ListarTodasAsync()
        {
            var despesas = await _context.Despesas.ToListAsync();
            var resultado = new List<DespesaRespostaDto>();

            foreach (var despesa in despesas)
            {
                resultado.Add(new DespesaRespostaDto
                {
                    Id = despesa.Id,
                    Descricao = despesa.Descricao,
                    Valor = despesa.Valor,
                    Data = despesa.Data,
                    CategoriaId = despesa.CategoriaId
                });
            }

            return resultado;
        }

        public async Task<DespesaRespostaDto> CriarAsync(CriarDespesaDto dto)
        {
            // Descrição obrigatória
            if (string.IsNullOrWhiteSpace(dto.Descricao))
            {
                throw new ArgumentException("A descrição da despesa é obrigatória.");
            }

            //  Valor precisa ser maior que zero
            if (dto.Valor <= 0)
            {
                throw new ArgumentException("O valor da despesa deve ser maior que zero.");
            }

            // A categoria precisa existir no banco
            var categoria = await _context.Categorias.FindAsync(dto.CategoriaId);
            if (categoria == null)
            {
                throw new ArgumentException("A categoria informada não existe.");
            }

            // Converte o DTO (formulário) na Model real (tabela do banco)
            var novaDespesa = new Despesa
            {
                Descricao = dto.Descricao,
                Valor = dto.Valor,
                Data = dto.Data,
                CategoriaId = dto.CategoriaId
            };

            _context.Despesas.Add(novaDespesa);
            await _context.SaveChangesAsync();

            return new DespesaRespostaDto
            {
                Id = novaDespesa.Id,
                Descricao = novaDespesa.Descricao,
                Valor = novaDespesa.Valor,
                Data = novaDespesa.Data,
                CategoriaId = novaDespesa.CategoriaId
            };
        }

        public async Task<DespesaRespostaDto?> AtualizarAsync(int id, CriarDespesaDto dto)
        {
            var despesaExistente = await _context.Despesas.FindAsync(id);

            if(despesaExistente == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(dto.Descricao))
            {
                throw new ArgumentException("A descrição da despesa é obrigatória");
            }

            if(dto.Valor <= 0)
            {
                throw new ArgumentException("O valor da despesa deve ser maior que zero");
            }

            var categoria = await _context.Categorias.FindAsync(dto.CategoriaId);
            if(categoria == null)
            {
                throw new ArgumentException("A categoria informada não existe.");
            }

            despesaExistente.Descricao = dto.Descricao;
            despesaExistente.Valor = dto.Valor;
            despesaExistente.Data = dto.Data;
            despesaExistente.CategoriaId = dto.CategoriaId;

            await _context.SaveChangesAsync();

            return new DespesaRespostaDto
            {
                Id = despesaExistente.Id,
                Descricao = despesaExistente.Descricao,
                Valor = despesaExistente.Valor,
                Data = despesaExistente.Data,
                CategoriaId = despesaExistente.CategoriaId
            };
        }

        public async Task<DespesaRespostaDto?> BuscarPorIdAsync(int id)
        {
            var buscarPorId = await _context.Despesas.FindAsync(id);

            if(buscarPorId == null)
            {
                return null;
            }

            return new DespesaRespostaDto
            {
                Id = buscarPorId.Id,
                Descricao = buscarPorId.Descricao,
                Valor = buscarPorId.Valor,
                Data = buscarPorId.Data,
                CategoriaId = buscarPorId.CategoriaId
            }; 
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var buscarPorId = await _context.Despesas.FindAsync(id);

            if( buscarPorId == null)
            {
                return false;
            }

            _context.Despesas.Remove(buscarPorId);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}