namespace ControleDeGastos.Api.DTOs
{
    public class ResumoAnualDto
    {
        public int Ano { get; set; }
        public decimal TotalAno { get; set; }
        public List<ResumoMesDto> PorMes { get; set; }
    }
}
