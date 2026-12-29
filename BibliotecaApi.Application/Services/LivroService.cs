using BibliotecaApi.Application.Common;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;

namespace BibliotecaApi.Application.Services
{
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _livros;

        public LivroService(ILivroRepository livros)
        {
            _livros = livros;
        }

        public Task<List<Livro>> ObterTodosAsync()
            => _livros.ObterTodosAsync();

        public async Task<Result<Livro>> ObterPorIdAsync(int id)
        {
            var livro = await _livros.ObterPorIdAsync(id);

            if (livro is null)
                return Result<Livro>.Falha(TipoDeErro.NaoEncontrado, "Livro não encontrado.");

            return Result<Livro>.Ok(livro);
        }

        public async Task<Result<Livro>> CadastrarAsync(LivroInputModel input)
        {
            if (await _livros.ExisteIsbnAsync(input.ISBN))
                return Result<Livro>.Falha(TipoDeErro.Conflito, "Já existe um livro cadastrado com este ISBN.");

            var livro = new Livro
            {
                Titulo = input.Titulo,
                Autor = input.Autor,
                ISBN = input.ISBN,
                DataPublicacao = input.DataPublicacao
            };

            await _livros.AdicionarAsync(livro);

            return Result<Livro>.Ok(livro);
        }

        public async Task<Result> RemoverAsync(int id)
        {
            var livro = await _livros.ObterPorIdAsync(id);

            if (livro is null)
                return Result.Falha(TipoDeErro.NaoEncontrado, "Livro não encontrado.");

            await _livros.RemoverAsync(livro);

            return Result.Ok();
        }
    }
}
