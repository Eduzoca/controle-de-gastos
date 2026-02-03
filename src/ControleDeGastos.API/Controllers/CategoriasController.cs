using ControleDeGastos.Application.DTOs;
using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Interfaces;
using ControleDeGastos.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace ControleDeGastos.API.Controllers;

/// <summary>
/// Controlador para gerenciar as categorias de transações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaRepository _repository;

    public CategoriasController(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Lista todas as categorias cadastradas.
    /// </summary>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Uma lista de categorias.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Categoria>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var categorias = await _repository.ListarTodasAsync(ct);
        return Ok(categorias);
    }

    /// <summary>
    /// Cria uma nova categoria.
    /// </summary>
    /// <param name="dto">Os dados para a nova categoria.</param>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>A categoria recém-criada.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Categoria), StatusCodes.Status201Created)]
    public async Task<IActionResult> Criar([FromBody] CriarCategoriaDto dto, CancellationToken ct)
    {
        var categoria = new Categoria(dto.Descricao, dto.Finalidade);
        await _repository.AdicionarAsync(categoria, ct);
        return CreatedAtAction(nameof(Listar), new { id = categoria.Id }, categoria);
    }

    /// <summary>
    /// Atualiza uma categoria existente.
    /// </summary>
    /// <param name="id">O ID da categoria a ser atualizada.</param>
    /// <param name="dto">Os novos dados para a categoria.</param>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Nenhum conteúdo.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] CriarCategoriaDto dto, CancellationToken ct)
    {
        var categoria = await _repository.ObterPorIdAsync(id, ct);
        if (categoria == null) return NotFound();

        categoria.Atualizar(dto.Descricao, dto.Finalidade);

        await _repository.AtualizarAsync(categoria, ct);
        return NoContent();
    }

    /// <summary>
    /// Deleta uma categoria.
    /// </summary>
    /// <remarks>A deleção será bloqueada se a categoria estiver em uso por alguma transação.</remarks>
    /// <param name="id">O ID da categoria a ser deletada.</param>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Nenhum conteúdo.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Deletar(Guid id, CancellationToken ct)
    {
        var categoria = await _repository.ObterPorIdAsync(id, ct);
        if (categoria == null) return NotFound();
        try
        {
            await _repository.DeletarAsync(categoria, ct);
            return NoContent();
        }
        catch (DbUpdateException) 
        {
            return BadRequest(new { Error = "Não é possível deletar a categoria pois ela está em uso por uma ou mais transações." });
        }

    }

    /// <summary>
    /// Retorna o resumo financeiro agrupado por categorias (Requisito Opcional).
    /// </summary>
    /// <param name="ct">O token para cancelamento da operação.</param>
    /// <returns>Um relatório com os totais de receitas e despesas para cada categoria e os totais gerais.</returns>
    [HttpGet("resumo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterResumoFinanceiro(CancellationToken ct)
    {
        var categorias = await _repository.ListarTodasComTransacoesAsync(ct);

        var resumo = categorias.Select(c => new ResumoCategoriaDto(
            c.Id,
            c.Descricao,
            TotalReceitas: c.Transacoes.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor),
            TotalDespesas: c.Transacoes.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor),
            Saldo: c.Transacoes.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor) - 
                   c.Transacoes.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor)
        )).ToList();

        var totalGeral = new RelatorioGeralCategoriasDto(
            resumo,
            TotalGeralReceitas: resumo.Sum(x => x.TotalReceitas),
            TotalGeralDespesas: resumo.Sum(x => x.TotalDespesas),
            SaldoGeral: resumo.Sum(x => x.Saldo)
        );

        return Ok(totalGeral);
    }
}