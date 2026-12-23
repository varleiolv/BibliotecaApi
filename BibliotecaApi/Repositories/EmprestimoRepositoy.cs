using BibliotecaApi.Entities;

namespace BibliotecaApi.Repositories
{
    public class EmprestimoRepositoy : IEmprestimoRepository
    {
        public Task AdicionarAsync(Emprestimo emprestimo)
        {
            throw new NotImplementedException();
        }

        public Task AtualizarAsync(Emprestimo emprestimo)
        {
            throw new NotImplementedException();
        }

        public Task<bool> LivroEstaEmprestadoAsync(int idLivro)
        {
            throw new NotImplementedException();
        }

        public Task<Emprestimo?> ObterPorIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
