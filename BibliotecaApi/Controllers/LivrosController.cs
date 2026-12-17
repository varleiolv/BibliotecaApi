using BibliotecaApi.Entities;
using BibliotecaApi.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/livros")]
    public class LivrosController : ControllerBase
    {
        private readonly LivrosDbContext _context;
        public LivrosController(LivrosDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarLivro(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id }, livro);
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var livros = await _context.Livros.ToListAsync();
            return Ok(livros);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var livro = await _context.Livros.FindAsync(id);

            if (livro is null)
                return NotFound();

            return Ok (livro);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover (int id)
        {
            var livro = await _context.Livros.FindAsync (id);

            if (livro is null)
                return NotFound();

            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
