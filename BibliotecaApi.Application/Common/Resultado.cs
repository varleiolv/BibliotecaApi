using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaApi.Application.Common
{
    public class Result
    {
        public bool Sucesso { get; protected set; }
        public TipoDeErro? Erro { get; protected set; }
        public string? Mensagem { get; protected set; }

        public static Result Ok() => new() { Sucesso = true };

        public static Result Falha(TipoDeErro erro, string mensagem)
            => new() { Erro = erro, Mensagem = mensagem };
    }

    public class Result<T> : Result
    {
        public T? Valor { get; private set; }

        public static Result<T> Ok(T valor) => new() { Sucesso = true, Valor = valor };

        public static new Result<T> Falha(TipoDeErro erro, string mensagem)
            => new() { Erro = erro, Mensagem = mensagem };
    }
}
