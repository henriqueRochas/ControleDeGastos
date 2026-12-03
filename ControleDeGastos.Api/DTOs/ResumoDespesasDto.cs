namespace ControleDeGastos.Api.DTOs
{
    public class ResumoDespesasDto
    {
        public decimal TotalGeral { get; set; }
        public int QuantidadeDespesas { get; set; }
        public List<ResumoCategoriaDto> PorCategoria { get; set; } = new List<ResumoCategoriaDto>();
    }
}
