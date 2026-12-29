using BibliotecaApi.Application.Common;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Application.Services;

public interface IEmprestimoService
{
    Task<Result<Emprestimo>> ObterPorIdAsync(int id);
    Task<Result<Emprestimo>> CadastrarAsync(EmprestimoInputModel input);
    Task<Result<DevolucaoViewModel>> DevolverAsync(int id);
}