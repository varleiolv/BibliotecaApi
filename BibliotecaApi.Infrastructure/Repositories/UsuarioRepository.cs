using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using BibliotecaApi.Infrastructure.Persistence;

namespace BibliotecaApi.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly LivrosDbContext _context;

        public UsuarioRepository(LivrosDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExisteAsync(int id)
            => _context.Usuarios.AnyAsync(u => u.Id == id);

        public Task<bool> ExisteEmailAsync(string email)
            => _context.Usuarios.AnyAsync(u => u.Email == email);

        public async Task<Usuario?> ObterPorIdAsync(int id)
            => await _context.Usuarios.FindAsync(id);
    }
}
