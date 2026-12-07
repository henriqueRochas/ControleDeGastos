namespace ControleDeGastos.Api.DTOs
{
    public class ResumoMesDto
    {
        public int Mes { get; set; }
        public int Dias { get; set; }
        public decimal Total { get; set; }
        public int QuantidadeDespesas { get; set; }
    }
}
