using ControleDeGastos.Domain.Enums;

namespace ControleDeGastos.Application.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para a criação de uma nova transação.
/// A validação dos dados é feita pela classe CriarTransacaoValidator.
/// </summary>
/// <param name="Descricao">A descrição da transação.</param>
/// <param name="Valor">O valor da transação.</param>
/// <param name="Tipo">O tipo da transação (Receita ou Despesa).</param>
/// <param name="PessoaId">O ID da pessoa associada.</param>
/// <param name="CategoriaId">O ID da categoria associada.</param>
public record CriarTransacaoDto(
    string Descricao,
    decimal Valor,
    TipoTransacao Tipo,
    Guid PessoaId,
    Guid CategoriaId
);