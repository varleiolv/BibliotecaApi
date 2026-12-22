using BibliotecaApi.Entities;
using BibliotecaApi.Models;
using BibliotecaApi.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuarioController : ControllerBase
    {
        private readonly LivrosDbContext _context;

        public UsuarioController(LivrosDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(UsuarioInputModel input)
        {
            var emailJaCadastrado = await _context.Usuarios.AnyAsync(x => x.Email == input.Email);

            if (emailJaCadastrado)
                return Conflict("Já existe um usuário com este e-mail.");

            var usuario = new Usuario
            {
                Nome = input.Nome,
                Email = input.Email
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, usuario);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario is null)
                return NotFound();

            return Ok(usuario);
        }
    }
}
