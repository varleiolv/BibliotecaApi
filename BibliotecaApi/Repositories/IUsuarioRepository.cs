using BibliotecaApi.Entities;

namespace BibliotecaApi.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorIdAsync(int id);
        Task<bool> ExisteEmailAsync(string email);
        Task<bool> ExisteAsync(int id);
        Task AdicionarAsync(Usuario usuario);
    }
}
