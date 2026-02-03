using ControleDeGastos.Application.DTOs;
using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;
using ControleDeGastos.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ControleDeGastos.API.Controllers;

/// <summary>
/// Controlador para gerenciar as pessoas do sistema.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PessoasController : ControllerBase
{
    private readonly IPessoaRepository _repository;

    public PessoasController(IPessoaRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Lista todas as pessoas cadastradas.
    /// </summary>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Uma lista de pessoas.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Pessoa>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var pessoas = await _repository.ListarTodasAsync(ct);
        return Ok(pessoas);
    }

    /// <summary>
    /// Cadastra uma nova pessoa.
    /// </summary>
    /// <param name="dto">Os dados da pessoa a ser criada.</param>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>A pessoa recém-criada.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Pessoa), StatusCodes.Status201Created)]
    public async Task<IActionResult> Criar([FromBody] CriarPessoaDto dto, CancellationToken ct)
    {
        var pessoa = new Pessoa(dto.Nome, dto.Idade);
        await _repository.AdicionarAsync(pessoa, ct);
        return CreatedAtAction(nameof(ObterResumoFinanceiro), new { id = pessoa.Id }, pessoa);
    }

    /// <summary>
    /// Deleta uma pessoa e, em cascata, todas as suas transações associadas.
    /// </summary>
    /// <param name="id">O ID da pessoa a ser deletada.</param>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Nenhum conteúdo.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deletar(Guid id, CancellationToken ct)
    {
        var pessoa = await _repository.ObterPorIdAsync(id, ct);
        if (pessoa == null) return NotFound();

        await _repository.DeletarAsync(pessoa, ct);
        return NoContent();
    }

    /// <summary>
    /// Retorna o relatório financeiro consolidado por pessoa.
    /// </summary>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Um relatório com os resumos financeiros de cada pessoa e os totais gerais.</returns>
    [HttpGet("resumo")]
    [ProducesResponseType(typeof(RelatorioGeralDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterResumoFinanceiro(CancellationToken ct)
    {
        var pessoas = await _repository.ListarTodasComTransacoesAsync(ct);

        var resumoPessoas = pessoas.Select(p => new ResumoPessoaDto(
            p.Id,
            p.Nome,
            p.Idade,
            TotalReceitas: p.Transacoes.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor),
            TotalDespesas: p.Transacoes.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor),
            Saldo: p.Transacoes.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor) - 
                   p.Transacoes.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor)
        )).ToList();

        var relatorio = new RelatorioGeralDto(
            resumoPessoas,
            TotalGeralReceitas: resumoPessoas.Sum(x => x.TotalReceitas),
            TotalGeralDespesas: resumoPessoas.Sum(x => x.TotalDespesas),
            SaldoGeral: resumoPessoas.Sum(x => x.Saldo)
        );

        return Ok(relatorio);
    }

    /// <summary>
    /// Atualiza os dados de uma pessoa existente.
    /// </summary>
    /// <param name="id">O ID da pessoa a ser atualizada.</param>
    /// <param name="dto">Os novos dados para a pessoa.</param>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Nenhum conteúdo.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] CriarPessoaDto dto, CancellationToken ct)
    {
        var pessoa = await _repository.ObterPorIdAsync(id, ct);
        if (pessoa == null) return NotFound();

        pessoa.Atualizar(dto.Nome, dto.Idade); 

        await _repository.AtualizarAsync(pessoa, ct);
        return NoContent();
    }
}