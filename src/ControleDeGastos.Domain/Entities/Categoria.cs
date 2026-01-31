using ControleDeGastos.Domain.Common;
using ControleDeGastos.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ControleDeGastos.Domain.Entities;

/// <summary>
/// Representa uma categoria para classificar as transações.
/// </summary>
public class Categoria : BaseEntity
{
    /// <summary>
    /// O texto descritivo da categoria.
    /// Ex: "Alimentação", "Salário", "Transporte".
    /// </summary>
    [MaxLength(400)]
    public string Descricao { get; private set; } = string.Empty;
    
    /// <summary>
    /// Define a finalidade da categoria, restringindo seu uso em transações.
    /// Pode ser Receita, Despesa ou Ambas.
    /// </summary>
    public TipoTransacao Finalidade { get; private set; }

    /// <summary>
    /// Coleção de transações associadas a esta categoria.
    /// Propriedade de navegação para o Entity Framework Core.
    /// </summary>
    public virtual ICollection<Transacao> Transacoes { get; private set; } = new List<Transacao>();

    /// <summary>
    /// Construtor protegido para uso do Entity Framework Core.
    /// </summary>
    protected Categoria() { }

    /// <summary>
    /// Cria uma nova instância de Categoria.
    /// </summary>
    /// <param name="descricao">A descrição da categoria.</param>
    /// <param name="finalidade">A finalidade da categoria (Receita, Despesa ou Ambas).</param>
    public Categoria(string descricao, TipoTransacao finalidade)
    {
        Descricao = descricao;
        Finalidade = finalidade;
    }

    /// <summary>
    /// Atualiza os dados de uma categoria existente.
    /// </summary>
    /// <param name="descricao">A nova descrição da categoria.</param>
    /// <param name="finalidade">A nova finalidade da categoria.</param>
    public void Atualizar(string descricao, TipoTransacao finalidade)
    {
        Descricao = descricao;
        Finalidade = finalidade;
    }
}