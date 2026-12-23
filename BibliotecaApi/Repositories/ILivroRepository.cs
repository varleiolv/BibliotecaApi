using BibliotecaApi.Entities;

namespace BibliotecaApi.Repositories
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
