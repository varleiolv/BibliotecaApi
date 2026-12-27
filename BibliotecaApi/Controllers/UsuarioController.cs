using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;


namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarios;

        public UsuarioController(IUsuarioRepository usuario)
        {
            _usuarios = usuario;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(UsuarioInputModel input)
        {
            var emailJaExiste = await _usuarios.ExisteEmailAsync(input.Email);

            if (emailJaExiste)
                return Conflict("Já existe um usuário com este e-mail.");

            var usuario = new Usuario
            {
                Nome = input.Nome,
                Email = input.Email
            };

            await _usuarios.AdicionarAsync(usuario);

            return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, usuario);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var usuario = await _usuarios.ObterPorIdAsync(id);

            if (usuario is null)
                return NotFound();

            return Ok(usuario);
        }
    }
}
