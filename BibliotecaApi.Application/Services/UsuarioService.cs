using BibliotecaApi.Application.Common;
using BibliotecaApi.Application.Models;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;

namespace BibliotecaApi.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarios;

        public UsuarioService(IUsuarioRepository usuarios)
        {
            _usuarios = usuarios;
        }

        public async Task<Result<Usuario>> ObterPorIdAsync(int id)
        {
            var usuario = await _usuarios.ObterPorIdAsync(id);

            if (usuario is null)
                return Result<Usuario>.Falha(TipoDeErro.NaoEncontrado, "Usuário não encontrado.");

            return Result<Usuario>.Ok(usuario);
        }

        public async Task<Result<Usuario>> CadastrarAsync(UsuarioInputModel input)
        {
            if (await _usuarios.ExisteEmailAsync(input.Email))
                return Result<Usuario>.Falha(TipoDeErro.Conflito, "Já existe um usuário com este e-mail.");

            var usuario = new Usuario
            {
                Nome = input.Nome,
                Email = input.Email
            };

            await _usuarios.AdicionarAsync(usuario);

            return Result<Usuario>.Ok(usuario);
        }
    }
}
