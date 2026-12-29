using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaApi.Application.Models
{
    public record DevolucaoViewModel(string Mensagem, int DiasAtraso, DateTime DataDevolucao);
}
