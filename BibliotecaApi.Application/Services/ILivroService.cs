using BibliotecaApi.Application.Common;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Application.Services;

public interface ILivroService
{
    Task<List<Livro>> ObterTodosAsync();
    Task<Result<Livro>> ObterPorIdAsync(int id);
    Task<Result<Livro>> CadastrarAsync(LivroInputModel input);
    Task<Result> RemoverAsync(int id);
}