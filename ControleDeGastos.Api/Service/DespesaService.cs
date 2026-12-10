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

        public async Task<DespesasPaginadasDto> ListarTodasAsync(int? categoriaId,int? mes, int? ano, string? descricao, decimal? valorMin, decimal? valorMax, int pagina = 1, int tamanhoPagina = 10)
        {
            if(pagina < 1)
            {
                pagina = 1;
            }

            if(tamanhoPagina < 1)
            {
                tamanhoPagina = 10;
            }

            if(tamanhoPagina > 50)
            {
                tamanhoPagina = 50;
            }

            var query = _context.Despesas
                .Include(d => d.Categoria)
                .AsQueryable();

            if(categoriaId != null)
            {
                query = query.Where(d => d.CategoriaId == categoriaId);
            }

            if(mes != null)
            {
                query = query.Where(d => d.Data.Month == mes);
            }

            if(ano != null)
            {
                query = query.Where(d => d.Data.Year == ano);
            }

            if (!string.IsNullOrWhiteSpace(descricao))
            {
                query = query.Where(d => d.Descricao.Contains(descricao));
            }

            if(valorMin != null)
            {
                query = query.Where(d => d.Valor >= valorMin);
            }

            if (valorMax != null)
            {
                query = query.Where(d => d.Valor <= valorMax);
            }

            int totalItens = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)totalItens / tamanhoPagina);

            int pular = (pagina - 1) * tamanhoPagina;

            var despesas = await query
                .OrderByDescending(d => d.Data)
                .Skip(pular)
                .Take(tamanhoPagina)
                .ToListAsync();

            var resultado = new List<DespesaRespostaDto>();

            foreach (var despesa in despesas)
            {
                string nomeCategoria = string.Empty;

                if(despesa.Categoria != null)
                {
                    nomeCategoria = despesa.Categoria.Nome;
                }

                // Monta o DTO
                resultado.Add(new DespesaRespostaDto
                {
                    Id = despesa.Id,
                    Descricao = despesa.Descricao,
                    Valor = despesa.Valor,
                    Data = despesa.Data,
                    CategoriaId = despesa.CategoriaId,
                    CategoriaNome = nomeCategoria,
                });
            }

            return new DespesasPaginadasDto
            {
                PaginaAtual = pagina,
                TamanhoPagina = tamanhoPagina,
                TotalItens = totalItens,
                TotalPaginas = totalPaginas,
                Itens = resultado
            };
        }

        public async Task<DespesaRespostaDto?> BuscarPorIdAsync(int id)
        {
            var despesa = await _context.Despesas
                .Include(d => d.Categoria)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (despesa == null)
            {
                return null;
            }

            string nomeCategoria = string.Empty;

            if(despesa.Categoria != null)
            {
                nomeCategoria = despesa.Categoria.Nome;
            }

            return new DespesaRespostaDto
            {
                Id = despesa.Id,
                Descricao = despesa.Descricao,
                Valor = despesa.Valor,
                Data = despesa.Data,
                CategoriaId = despesa.CategoriaId,
                CategoriaNome= nomeCategoria
            };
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
                CategoriaId = dto.CategoriaId,
            };

            _context.Despesas.Add(novaDespesa);
            await _context.SaveChangesAsync();

            return new DespesaRespostaDto
            {
                Id = novaDespesa.Id,
                Descricao = novaDespesa.Descricao,
                Valor = novaDespesa.Valor,
                Data = novaDespesa.Data,
                CategoriaId = novaDespesa.CategoriaId,
                CategoriaNome = categoria.Nome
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
                CategoriaId = despesaExistente.CategoriaId,
                CategoriaNome = categoria.Nome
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

        public async Task<ResumoDespesasDto> ObterResumoAsync(int? mes, int? ano)
        {
            var query = _context.Despesas
                .Include(d => d.Categoria)
                .AsQueryable();

            if (mes != null)
            {
                query = query.Where(d => d.Data.Month == mes);
            }

            if(ano != null)
            {
                query = query.Where(d => d.Data.Year == ano);
            }

            var despesas = await query.ToListAsync();

            decimal totalGeral = despesas.Sum(d => d.Valor);
            int quantidade = despesas.Count();

            var gruposPorCategoria = despesas.GroupBy(d => d.CategoriaId);
            var listaPorCategoria = new List<ResumoCategoriaDto>();

            foreach(var grupo in gruposPorCategoria)
            {
                var primeiraDespesa = grupo.First();
                string nomeCategoria = string.Empty;

                if(primeiraDespesa.Categoria != null)
                {
                    nomeCategoria = primeiraDespesa.Categoria.Nome;
                }

                decimal totalDaCategoria = grupo.Sum(d => d.Valor);
                int TotalDeDespesasPorCategoria = grupo.Count();

                listaPorCategoria.Add(new ResumoCategoriaDto
                {
                    CategoriaId = grupo.Key,
                    CategoriaNome = nomeCategoria,
                    Total = totalDaCategoria,
                    QuantidadeDespesas = TotalDeDespesasPorCategoria
                });     
            }

            listaPorCategoria = listaPorCategoria.OrderByDescending(c => c.Total).ToList();
            return new ResumoDespesasDto
            {
                TotalGeral = totalGeral,
                QuantidadeDespesas = quantidade,
                PorCategoria = listaPorCategoria
            };
        }

        public async Task<ResumoAnualDto> ObterResumoAnualAsync(int ano)
        {
            var despesasAnuais = await _context.Despesas.Where(d => d.Data.Year == ano).ToListAsync();

            var totalAnual = despesasAnuais.Sum(d => d.Valor);

            var gruposPorMes = despesasAnuais.GroupBy(d => d.Data.Month);

            var listaPorMes = new List<ResumoMesDto>();

            foreach(var grupo in gruposPorMes)
            {
                var totalDoMes = grupo.Sum(d => d.Valor);
                int quantidadeDoMes = grupo.Count();


                listaPorMes.Add(new ResumoMesDto
                {
                    Mes = grupo.Key,
                    Total = totalDoMes,
                    QuantidadeDespesas = quantidadeDoMes
                });

            }

            listaPorMes = listaPorMes.OrderByDescending(d => d.Mes).ToList();
            return new ResumoAnualDto
            {
                Ano = ano,
                TotalAno = totalAnual,
                PorMes = listaPorMes
            };
        }

        public async Task<List<ResumoTotaisPorAnoDto>> TotaisPorAnoAsync()
        {
            var despesa = await _context.Despesas.ToListAsync();

            var grupoAno = despesa.GroupBy(d => d.Data.Year);

            var listaPorAno = new List<ResumoTotaisPorAnoDto>();

            foreach(var grupo in grupoAno)
            {
                var totalDoAno = grupo.Sum(d => d.Valor);
                int quantidadeAnual = grupo.Count();

                listaPorAno.Add(new ResumoTotaisPorAnoDto
                {
                    Ano = grupo.Key,
                    Total = totalDoAno,
                    QuantidadeDespesas = quantidadeAnual,
                });

            }

            listaPorAno = listaPorAno.OrderByDescending(d => d.Ano).ToList();
            return listaPorAno;
        }
    }
}