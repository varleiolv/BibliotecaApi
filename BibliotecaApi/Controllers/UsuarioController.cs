using BibliotecaApi.Application.Models;
using BibliotecaApi.Application.Services;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;
using BibliotecaApi.Extensions;
using Microsoft.AspNetCore.Mvc;


namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(UsuarioInputModel input)
        {
            var result = await _usuarioService.CadastrarAsync(input);

            if (!result.Sucesso)
                return this.ParaErro(result);

            var usuario = result.Valor!;
            return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, usuario);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var result = await _usuarioService.ObterPorIdAsync(id);

            return result.Sucesso ? Ok(result.Valor) : this.ParaErro(result);
        }
    }
}
