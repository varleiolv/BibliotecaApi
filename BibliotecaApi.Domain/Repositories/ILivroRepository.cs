using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Domain.Repositories
{
    public interface ILivroRepository
    {
        Task<List<Livro>> ObterTodosAsync();
        Task<Livro?> ObterPorIdAsync(int id);
        Task<bool> ExisteIsbnAsync(string isbn);
        Task<bool> ExisteAsync(int id);
        Task AdicionarAsync(Livro livro);
        Task RemoverAsync(Livro livro);
    }
}
