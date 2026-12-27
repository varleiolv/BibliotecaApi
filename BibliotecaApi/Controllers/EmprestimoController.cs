using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaApi.Domain.Repositories;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/emprestimos")]
    public class EmprestimoController : ControllerBase
    {
        private readonly IEmprestimoRepository _emprestimos;
        private readonly IUsuarioRepository _usuarios;
        private readonly ILivroRepository _livros;
        private const int PrazoEmDias = 10;

        public EmprestimoController(ILivroRepository livros, IUsuarioRepository usuarios, IEmprestimoRepository emprestimos)
        {
            _livros = livros;
            _usuarios = usuarios;
            _emprestimos = emprestimos;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(EmprestimoInputModel input)
        {
            var usuarioExiste = await _usuarios.ExisteAsync(input.IdUsuario);
            if (!usuarioExiste)
                return NotFound("Usuário não encontrado.");

            var livroExiste = await _livros.ExisteAsync(input.IdLivro);
            if (!livroExiste)
                return NotFound("Livro não encontrado.");

            var livroEmprestado = await _emprestimos.LivroEstaEmprestadoAsync(input.IdLivro);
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

            await _emprestimos.AdicionarAsync(emprestimo);

            return CreatedAtAction(nameof(ObterPorId), new { id = emprestimo.Id }, emprestimo);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var emprestimo = await _emprestimos.ObterPorIdAsync(id);

            if (emprestimo is null)
                return NotFound();

            return Ok(emprestimo);
        }

        [HttpPut("{id}/devolucao")]
        public async Task<IActionResult> Devolver(int id)
        {
            var emprestimo = await _emprestimos.ObterPorIdAsync(id);

            if (emprestimo is null)
                return NotFound("Empréstimo não encontrado.");

            if (emprestimo.DataDevolucaoReal is not null)
                return Conflict("Este livro já foi devolvido");

            var hoje = DateTime.Now;
            emprestimo.DataDevolucaoReal = hoje;

            await _emprestimos.AtualizarAsync(emprestimo);

            var diasAtraso = (hoje.Date - emprestimo.DataDevolucaoPrevista.Date).Days;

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
