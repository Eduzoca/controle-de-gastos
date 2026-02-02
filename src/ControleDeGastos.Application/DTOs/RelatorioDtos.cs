namespace ControleDeGastos.Application.DTOs;

/// <summary>
/// DTO que resume a situação financeira de uma única pessoa.
/// </summary>
/// <param name="Id">O identificador da pessoa.</param>
/// <param name="Nome">O nome da pessoa.</param>
/// <param name="Idade">A idade da pessoa.</param>
/// <param name="TotalReceitas">A soma de todas as receitas da pessoa.</param>
/// <param name="TotalDespesas">A soma de todas as despesas da pessoa.</param>
/// <param name="Saldo">O resultado de TotalReceitas - TotalDespesas.</param>
public record ResumoPessoaDto(
    Guid Id,
    string Nome,
    int Idade,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal Saldo
);

/// <summary>
/// DTO que representa o relatório financeiro geral, consolidando os resumos de todas as pessoas.
/// </summary>
/// <param name="Pessoas">A lista de resumos financeiros de cada pessoa.</param>
/// <param name="TotalGeralReceitas">A soma das receitas de todas as pessoas.</param>
/// <param name="TotalGeralDespesas">A soma das despesas de todas as pessoas.</param>
/// <param name="SaldoGeral">O saldo líquido total (TotalGeralReceitas - TotalGeralDespesas).</param>
public record RelatorioGeralDto(
    List<ResumoPessoaDto> Pessoas,
    decimal TotalGeralReceitas,
    decimal TotalGeralDespesas,
    decimal SaldoGeral
);

/// <summary>
/// DTO que resume a situação financeira de uma única categoria.
/// </summary>
/// <param name="Id">O identificador da categoria.</param>
/// <param name="Descricao">A descrição da categoria.</param>
/// <param name="TotalReceitas">Total de receitas vinculadas a esta categoria.</param>
/// <param name="TotalDespesas">Total de despesas vinculadas a esta categoria.</param>
/// <param name="Saldo">Saldo líquido da categoria.</param>
public record ResumoCategoriaDto(
    Guid Id,
    string Descricao,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal Saldo
);

/// <summary>
/// DTO para o relatório consolidado de categorias.
/// </summary>
public record RelatorioGeralCategoriasDto(
    List<ResumoCategoriaDto> Categorias,
    decimal TotalGeralReceitas,
    decimal TotalGeralDespesas,
    decimal SaldoGeral
);