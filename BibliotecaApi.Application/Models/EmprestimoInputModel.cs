using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Application.Models
{
    public class EmprestimoInputModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "IdUsuario inválido.")]
        public int IdUsuario { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "IdLivro inválido.")]
        public int IdLivro { get; set; }
    }
}
