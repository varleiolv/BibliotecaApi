using BibliotecaApi.Application.Models;
using BibliotecaApi.Application.Services;
using BibliotecaApi.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/livros")]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroService _livroService;
        public LivrosController(ILivroService livroService)
        {
            _livroService = livroService;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(LivroInputModel input)
        {
            var result = await _livroService.CadastrarAsync(input);

            if (!result.Sucesso)
                return this.ParaErro(result);

            var livro = result.Valor!;
            return CreatedAtAction(nameof(ObterPorId), new { id = livro.Id }, livro);
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            return Ok(await _livroService.ObterTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var result = await _livroService.ObterPorIdAsync(id);

            return result.Sucesso ? Ok(result.Valor) : this.ParaErro(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            var result = await _livroService.RemoverAsync(id);

            return result.Sucesso ? NoContent() : this.ParaErro(result);
        }
    }
}
