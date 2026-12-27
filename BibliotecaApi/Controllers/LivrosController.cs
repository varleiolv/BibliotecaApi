using BibliotecaApi.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Repositories;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/livros")]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _livros;
        public LivrosController(ILivroRepository livros)
        {
            _livros = livros;
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarLivro(LivroInputModel input)
        {
            var isbnJaExiste = await _livros.ExisteIsbnAsync(input.ISBN);

            if (isbnJaExiste)
                return Conflict("Já existe um livro cadastrado com este ISBN.");

            var livro = new Livro
            {
                Titulo = input.Titulo,
                Autor = input.Autor,
                ISBN = input.ISBN,
                DataPublicacao = input.DataPublicacao,
            };

            await _livros.AdicionarAsync(livro);

            return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id }, livro);
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var livros = await _livros.ObterTodosAsync();
            return Ok(livros);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var livro = await _livros.ObterPorIdAsync(id);

            if (livro is null)
                return NotFound();

            return Ok (livro);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover (int id)
        {
            var livro = await _livros.ObterPorIdAsync(id);

            if (livro is null)
                return NotFound();

            await _livros.RemoverAsync(livro);

            return NoContent();
        }
    }
}
