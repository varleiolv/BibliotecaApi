using BibliotecaApi.Entities;

namespace BibliotecaApi.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        public Task AdicionarAsync(Usuario usuario)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public Task<Usuario?> ObterPorIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
