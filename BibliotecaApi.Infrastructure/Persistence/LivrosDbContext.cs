using BibliotecaApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Infrastructure.Persistence
{
    public class LivrosDbContext : DbContext
    {
        public LivrosDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Livro> Livros => Set<Livro>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Livro>(e =>
            {
                e.Property(l => l.Titulo).HasMaxLength(200).IsRequired();
                e.Property(l => l.Autor).HasMaxLength(150).IsRequired();
                e.Property(l => l.ISBN).HasMaxLength(13).IsRequired();
                e.HasIndex(l => l.ISBN).IsUnique();
            });

            modelBuilder.Entity<Usuario>(e =>
            {
                e.Property(u => u.Nome).HasMaxLength(150).IsRequired();
                e.Property(u => u.Email).HasMaxLength(256).IsRequired();
                e.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Emprestimo>(e =>
            {
                e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);

                e.HasOne<Livro>().WithMany().HasForeignKey(x => x.IdLivro).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
