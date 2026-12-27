using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;
using BibliotecaApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Infrastructure.Repositories
{
    public class EmprestimoRepositoy : IEmprestimoRepository
    {
        private readonly LivrosDbContext _context;

        public EmprestimoRepositoy(LivrosDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Emprestimo emprestimo)
        {
            _context.Emprestimos.Add(emprestimo);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Emprestimo emprestimo)
        {
            _context.Emprestimos.Update(emprestimo);
            await _context.SaveChangesAsync();
        }

        public Task<bool> LivroEstaEmprestadoAsync(int idLivro)
           => _context.Emprestimos.AnyAsync(e => e.IdLivro == idLivro && e.DataDevolucaoReal == null);

        public async Task<Emprestimo?> ObterPorIdAsync(int id)
            => await _context.Emprestimos.FindAsync(id);
    }
}
