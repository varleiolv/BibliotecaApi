using BibliotecaApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Persistence
{
    public class LivrosDbContext : DbContext
    {
        public LivrosDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Livro> Livros => Set<Livro>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    }
}
