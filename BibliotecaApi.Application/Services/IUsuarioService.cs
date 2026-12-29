using BibliotecaApi.Application.Common;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaApi.Application.Services
{
    public interface IUsuarioService
    {
        Task<Result<Usuario>> ObterPorIdAsync(int id);
        Task<Result<Usuario>> CadastrarAsync(UsuarioInputModel input);
    }
}
