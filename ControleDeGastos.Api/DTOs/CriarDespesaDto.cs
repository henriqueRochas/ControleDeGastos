using System.ComponentModel.DataAnnotations;

namespace ControleDeGastos.Api.DTOs
{
    public class CriarDespesaDto
    {
        [Required(ErrorMessage ="A descrição da despesa é obrigatória.")]
        public string Descricao { get; set; } = string.Empty;

        [Range(0.1,1000000, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }
        public  DateTime Data {  get; set; }

        [Range(1, 1000000, ErrorMessage = "O ID tem que ser maior ou igual a um.")]
        public int CategoriaId { get; set; }
    }
}
