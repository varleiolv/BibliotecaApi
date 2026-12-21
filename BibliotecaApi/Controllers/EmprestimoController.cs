using BibliotecaApi.Entities;
using BibliotecaApi.Models;
using BibliotecaApi.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Controllers
{
    public class EmprestimoController : ControllerBase
    {
        private readonly LivrosDbContext _context;

        public EmprestimoController(LivrosDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(EmprestimoInputModel input)
        {
            var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == input.IdUsuario);
            if (!usuarioExiste)
                return NotFound("Usuário não encontrado.");

            var livroExiste = await _context.Livros.AnyAsync(l => l.Id == input.IdLivro);
            if (!livroExiste)
                return NotFound("Livro não encontrado.");

            var emprestimo = new Emprestimo
            {
                IdUsuario = input.IdUsuario,
                IdLivro = input.IdLivro,
                DataEmprestimo = DateTime.Now
            };

            _context.Emprestimos.Add(emprestimo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObterPorId), new { id = emprestimo.Id }, emprestimo);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var emprestimo = await _context.Emprestimos.FindAsync(id);

            if (emprestimo is null)
                return NotFound();

            return Ok(emprestimo);
        }
    }
}
