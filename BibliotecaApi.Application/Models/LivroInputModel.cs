using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Application.Models
{
    public class LivroInputModel : IValidatableObject
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O autor é obrigatório.")]
        [StringLength(200, ErrorMessage = "O autor deve ter no máximo 150 caracteres.")]
        public string Autor { get; set; } = string.Empty;

        [Required(ErrorMessage = "O ISBN é obrigatório.")]
        [RegularExpression(@"^(\d{10}|\d{13})$", ErrorMessage = "O ISBN deve ter 10 ou 13 dígitos, apenas números.")]
        public string ISBN { get; set; } = string.Empty;

        [Range(1450, 9999, ErrorMessage = "Ano de publicação inválido.")]
        public int DataPublicacao { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DataPublicacao > DateTime.Now.Year)
            {
                yield return new ValidationResult(
                    "O ano de publicação não pode ser no futuro.",
                    new[] { nameof(DataPublicacao) });
            }
        }
    }
}
