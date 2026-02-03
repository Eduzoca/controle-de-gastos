using ControleDeGastos.Application.DTOs;
using ControleDeGastos.Application.Interfaces;
using ControleDeGastos.Domain.Enums;
using ControleDeGastos.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

namespace ControleDeGastos.API.Controllers;

/// <summary>
/// Controlador para gerenciar transações financeiras.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TransacoesController : ControllerBase
{
    private readonly ITransacaoService _service;
    private readonly ITransacaoRepository _repository;

    public TransacoesController(ITransacaoService service, ITransacaoRepository repository)
    {
        _service = service;
        _repository = repository;
    }

    /// <summary>
    /// Cria uma nova transação financeira.
    /// </summary>
    /// <remarks>
    /// A validação das regras de negócio é feita de forma centralizada antes da execução deste método.
    /// Ex: Menores de idade não podem registrar receitas; o valor deve ser positivo.
    /// </remarks>
    /// <param name="dto">Dados da transação.</param>
    /// <param name="ct">Token de cancelamento da operação assíncrona.</param>
    /// <returns>O ID da transação recém-criada.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarTransacaoDto dto, CancellationToken ct)
    {
        try 
        {
            var id = await _service.CriarAsync(dto, ct);
            return Created(string.Empty, new { Id = id });
        }
        catch (ValidationException ex)
        {
            // Formata os erros do FluentValidation para o padrão que o frontend espera (errors: { Field: ["Error"] })
            var errors = ex.Errors.GroupBy(e => e.PropertyName)
                                  .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(new { Errors = errors });
        }
    }

    /// <summary>
    /// Lista o histórico de transações com suporte a múltiplos filtros opcionais.
    /// </summary>
    /// <remarks>
    /// A filtragem é realizada diretamente no banco de dados para maior eficiência.
    /// </remarks>
    /// <param name="pessoaId">Filtra por ID da pessoa (opcional).</param>
    /// <param name="tipo">Filtra por tipo: 0=Despesa, 1=Receita (opcional).</param>
    /// <param name="categoriaId">Filtra por ID de categoria (opcional).</param>
    /// <param name="termoBusca">Busca textual na descrição (case-insensitive, opcional).</param>
    /// <param name="dataInicio">Data inicial para filtro por período (opcional).</param>
    /// <param name="dataFim">Data final para filtro por período (opcional).</param>
    /// <param name="ct">Token de cancelamento da operação assíncrona.</param>
    /// <returns>Uma lista detalhada de transações que correspondem aos filtros.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TransacaoDetalheDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarHistorico(
        [FromQuery] Guid? pessoaId,
        [FromQuery] TipoTransacao? tipo,
        [FromQuery] Guid? categoriaId,
        [FromQuery] string? termoBusca,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        CancellationToken ct)
    {
        var transacoes = await _repository.ListarTodasComDetalhesAsync(pessoaId, tipo, categoriaId, termoBusca, dataInicio, dataFim, ct);

        var resultado = transacoes.Select(t => new TransacaoDetalheDto(
            t.Id,
            t.Descricao,
            t.Valor,
            t.Tipo.ToString(),
            t.Data,
            t.Pessoa?.Nome ?? "Desconhecido",
            t.Categoria?.Descricao ?? "Sem Categoria"
        ));

        return Ok(resultado);
    }
}