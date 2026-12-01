namespace ControleDeGastos.Api.DTOs
{
    public class DespesaRespostaDto
    {
        public int Id {  get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime Data {  get; set; }
        public int CategoriaId { get; set; }
    }
}
