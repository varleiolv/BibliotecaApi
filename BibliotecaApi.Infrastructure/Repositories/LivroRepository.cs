using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;
using BibliotecaApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Infrastructure.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly LivrosDbContext _context;

        public LivroRepository(LivrosDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExisteAsync(int id) 
            => _context.Livros.AnyAsync(l => l.Id == id);

        public Task<bool> ExisteIsbnAsync(string isbn)
            => _context.Livros.AnyAsync(l => l.ISBN == isbn);

        public async Task<Livro?> ObterPorIdAsync(int id)
            => await _context.Livros.FindAsync(id);

        public Task<List<Livro>> ObterTodosAsync()
            => _context.Livros.ToListAsync();

        public async Task RemoverAsync(Livro livro)
        {
            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();
        }
    }
}
