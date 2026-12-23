using BibliotecaApi.Entities;
using BibliotecaApi.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Repositories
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

        public Task<bool> ExisteAsync(int id) => _context.Livros.AnyAsync(l => l.Id == id);

        public Task<bool> ExisteIsbnAsync(string isbn)
        {
            throw new NotImplementedException();
        }

        public Task<Livro?> ObterPorIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Livro>> ObterTodosAsync()
        {
            throw new NotImplementedException();
        }

        public Task RemoverAsync(Livro livro)
        {
            throw new NotImplementedException();
        }
    }
}
