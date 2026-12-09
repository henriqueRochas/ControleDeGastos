using System.ComponentModel.DataAnnotations;

namespace ControleDeGastos.Api.DTOs
{
    public class CriarCategoriaDto
    {
        [Required(ErrorMessage ="O nome do produto é obrigatório.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage ="O nome deve ter entre 2 e 50 caracteres.")]
        public string Nome { get; set; } = string.Empty;
    }
}
