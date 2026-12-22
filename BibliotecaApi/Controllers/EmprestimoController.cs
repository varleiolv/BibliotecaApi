using BibliotecaApi.Entities;
using BibliotecaApi.Models;
using BibliotecaApi.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/emprestimos")]
    public class EmprestimoController : ControllerBase
    {
        private readonly LivrosDbContext _context;
        private const int PrazoEmDias = 10;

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

            var livroEmprestado = await _context.Emprestimos.AnyAsync(x => x.IdLivro == input.IdLivro && x.DataDevolucaoReal == null);
            if (livroEmprestado)
                return Conflict("Este livro já está emprestado.");

            var agora = DateTime.Now;

            var emprestimo = new Emprestimo
            {
                IdUsuario = input.IdUsuario,
                IdLivro = input.IdLivro,
                DataEmprestimo = agora,
                DataDevolucaoPrevista = agora.AddDays(PrazoEmDias)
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

        [HttpPut("{id}/devolucao")]
        public async Task<IActionResult> Devolver(int id)
        {
            var emprestimo = await _context.Emprestimos.FindAsync(id);

            if (emprestimo is null)
                return NotFound("Empréstimo não encontrado.");

            if (emprestimo.DataDevolucaoReal is not null)
                return Conflict("Este livro já foi devolvido");

            var hoje = DateTime.Now;
            emprestimo.DataDevolucaoReal = hoje;
            await _context.SaveChangesAsync();

            var diasAtraso = (DateTime.Now - emprestimo.DataDevolucaoPrevista.Date).Days;

            var mensagem = diasAtraso > 0 ? $"Livro devolvido com {diasAtraso} dia(s) de atraso." : "Livro devolvido em dia.";

            return Ok(new
            {
                mensagem,
                diasAtraso = Math.Max(diasAtraso, 0),
                dataDevolucao = emprestimo.DataDevolucaoReal
            });
        }
    }
}
