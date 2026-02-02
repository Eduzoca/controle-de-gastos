namespace ControleDeGastos.Application.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para exibir os detalhes de uma transação no histórico.
/// </summary>
/// <param name="Id">O ID da transação.</param>
/// <param name="Descricao">A descrição da transação.</param>
/// <param name="Valor">O valor da transação.</param>
/// <param name="Tipo">O tipo da transação (Receita ou Despesa).</param>
/// <param name="Data">A data em que a transação ocorreu.</param>
/// <param name="PessoaNome">O nome da pessoa associada à transação.</param>
/// <param name="CategoriaDescricao">A descrição da categoria associada à transação.</param>
public record TransacaoDetalheDto(
    Guid Id,
    string Descricao,
    decimal Valor,
    string Tipo,
    DateTime Data,
    string PessoaNome,
    string CategoriaDescricao
);