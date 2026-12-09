namespace ControleDeGastos.Api.DTOs
{
    public class CategoriaDetalheDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal TotalGasto { get; set; }
        public int QuantidadeDespesas { get; set; }
        public List<DespesaRespostaDto> Despesas { get; set; } = new List<DespesaRespostaDto>();
    }
}
