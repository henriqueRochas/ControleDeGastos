namespace ControleDeGastos.Api.DTOs
{
    public class DespesasPaginadasDto
    {
        public int PaginaAtual { get; set; }
        public int TamanhoPagina { get; set; }
        public int TotalItens { get; set; }
        public int TotalPaginas {  get; set; }
        public List<DespesaRespostaDto> Itens { get; set; } = new List<DespesaRespostaDto>();
    }
}
