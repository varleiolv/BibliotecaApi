using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorIdAsync(int id);
        Task<bool> ExisteEmailAsync(string email);
        Task<bool> ExisteAsync(int id);
        Task AdicionarAsync(Usuario usuario);
    }
}
