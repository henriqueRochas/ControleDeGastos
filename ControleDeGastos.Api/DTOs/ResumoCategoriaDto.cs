namespace ControleDeGastos.Api.DTOs
{
    public class ResumoCategoriaDto
    {
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public int QuantidadeDespesas { get; set; }
    }
}
