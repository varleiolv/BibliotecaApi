using BibliotecaApi.Application.Common;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;

namespace BibliotecaApi.Application.Services
{
    public class EmprestimoService : IEmprestimoService
    {
        private const int PrazoEmDias = 7;

        private readonly IEmprestimoRepository _emprestimos;
        private readonly IUsuarioRepository _usuarios;
        private readonly ILivroRepository _livros;

        public EmprestimoService(
            IEmprestimoRepository emprestimos,
            IUsuarioRepository usuarios,
            ILivroRepository livros)
        {
            _emprestimos = emprestimos;
            _usuarios = usuarios;
            _livros = livros;
        }

        public async Task<Result<Emprestimo>> ObterPorIdAsync(int id)
        {
            var emprestimo = await _emprestimos.ObterPorIdAsync(id);

            if (emprestimo is null)
                return Result<Emprestimo>.Falha(TipoDeErro.NaoEncontrado, "Empréstimo não encontrado.");

            return Result<Emprestimo>.Ok(emprestimo);
        }

        public async Task<Result<Emprestimo>> CadastrarAsync(EmprestimoInputModel input)
        {
            if (!await _usuarios.ExisteAsync(input.IdUsuario))
                return Result<Emprestimo>.Falha(TipoDeErro.NaoEncontrado, "Usuário não encontrado.");

            if (!await _livros.ExisteAsync(input.IdLivro))
                return Result<Emprestimo>.Falha(TipoDeErro.NaoEncontrado, "Livro não encontrado.");

            if (await _emprestimos.LivroEstaEmprestadoAsync(input.IdLivro))
                return Result<Emprestimo>.Falha(TipoDeErro.Conflito, "Este livro já está emprestado.");

            var agora = DateTime.Now;

            var emprestimo = new Emprestimo
            {
                IdUsuario = input.IdUsuario,
                IdLivro = input.IdLivro,
                DataEmprestimo = agora,
                DataDevolucaoPrevista = agora.AddDays(PrazoEmDias)
            };

            await _emprestimos.AdicionarAsync(emprestimo);

            return Result<Emprestimo>.Ok(emprestimo);
        }

        public async Task<Result<DevolucaoViewModel>> DevolverAsync(int id)
        {
            var emprestimo = await _emprestimos.ObterPorIdAsync(id);

            if (emprestimo is null)
                return Result<DevolucaoViewModel>.Falha(TipoDeErro.NaoEncontrado, "Empréstimo não encontrado.");

            if (emprestimo.DataDevolucaoReal is not null)
                return Result<DevolucaoViewModel>.Falha(TipoDeErro.Conflito, "Este livro já foi devolvido.");

            var hoje = DateTime.Now;
            emprestimo.DataDevolucaoReal = hoje;
            await _emprestimos.AtualizarAsync(emprestimo);

            var diasAtraso = (hoje.Date - emprestimo.DataDevolucaoPrevista.Date).Days;

            var mensagem = diasAtraso > 0
                ? $"Livro devolvido com {diasAtraso} dia(s) de atraso."
                : "Livro devolvido em dia.";

            return Result<DevolucaoViewModel>.Ok(
                new DevolucaoViewModel(mensagem, Math.Max(diasAtraso, 0), hoje));
        }
    }
}
