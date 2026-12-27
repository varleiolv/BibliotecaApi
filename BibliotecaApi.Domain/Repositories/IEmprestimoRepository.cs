using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Domain.Repositories
{
    public interface IEmprestimoRepository
    {
        Task<Emprestimo?> ObterPorIdAsync(int id);
        Task<bool> LivroEstaEmprestadoAsync(int idLivro);
        Task AdicionarAsync(Emprestimo emprestimo);
        Task AtualizarAsync(Emprestimo emprestimo);
    }
}
