using BibliotecaApi.Application.Models;
using BibliotecaApi.Application.Services;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Domain.Repositories;
using BibliotecaApi.Extensions;
using BibliotecaApi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Controllers
{
    [ApiController]
    [Route("api/emprestimos")]
    public class EmprestimoController : ControllerBase
    {
        private readonly IEmprestimoService _emprestimoService;

        public EmprestimoController(IEmprestimoService emprestimoService)
        {
            _emprestimoService = emprestimoService;
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(EmprestimoInputModel input)
        {
            var result = await _emprestimoService.CadastrarAsync(input);

            if (!result.Sucesso)
                return this.ParaErro(result);

            var emprestimo = result.Valor!;
            return CreatedAtAction(nameof(ObterPorId), new { id = emprestimo.Id }, emprestimo);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var result = await _emprestimoService.ObterPorIdAsync(id);

            return result.Sucesso ? Ok(result.Valor) : this.ParaErro(result);
        }

        [HttpPut("{id}/devolucao")]
        public async Task<IActionResult> Devolver(int id)
        {
            var result = await _emprestimoService.DevolverAsync(id);

            return result.Sucesso ? Ok(result.Valor) : this.ParaErro(result);
        }
    }
}
