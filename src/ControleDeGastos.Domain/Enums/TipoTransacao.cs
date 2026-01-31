namespace ControleDeGastos.Domain.Enums;

/// <summary>
/// Define a natureza financeira de uma transação ou a finalidade de uma categoria.
/// </summary>
public enum TipoTransacao
{
    /// <summary>
    /// Representa uma saída de fundos (gasto).
    /// </summary>
    Despesa = 0,

    /// <summary>
    /// Representa uma entrada de fundos (ganho).
    /// </summary>
    Receita = 1,
    
    /// <summary>
    /// Usado exclusivamente por Categorias para indicar que podem ser associadas tanto a Despesas quanto a Receitas.
    /// Uma transação nunca pode ter este tipo.
    /// </summary>
    Ambas = 2 
}