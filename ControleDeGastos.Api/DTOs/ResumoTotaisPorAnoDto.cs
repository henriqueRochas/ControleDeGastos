namespace ControleDeGastos.Api.DTOs
{
    public class ResumoTotaisPorAnoDto
    {
        public int Ano {  get; set; }
        public decimal Total { get; set; }
        public int QuantidadeDespesas{ get; set; }
    }
}
