using BibliotecaApi.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Extensions
{
    public static class ResultadoExtensions
    {
        public static IActionResult ParaErro(this ControllerBase controller, Result result)
            => result.Erro switch
            {
                TipoDeErro.NaoEncontrado => controller.NotFound(result.Mensagem),
                TipoDeErro.Conflito => controller.Conflict(result.Mensagem),
                _ => controller.BadRequest(result.Mensagem)
            };
    }

}
