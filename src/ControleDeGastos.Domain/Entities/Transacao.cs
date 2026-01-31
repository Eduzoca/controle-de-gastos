using ControleDeGastos.Domain.Common;
using ControleDeGastos.Domain.Enums;

namespace ControleDeGastos.Domain.Entities;

/// <summary>
/// Representa uma transação financeira, que pode ser uma receita ou uma despesa.
/// </summary>
public class Transacao : BaseEntity
{
    /// <summary>
    /// Descrição da transação. Ex: "Compra no supermercado".
    /// </summary>
    public string Descricao { get; private set; } = string.Empty;

    /// <summary>
    /// O valor monetário da transação. Deve ser sempre um número positivo.
    /// </summary>
    public decimal Valor { get; private set; }

    /// <summary>
    /// O tipo da transação (Receita ou Despesa).
    /// </summary>
    public TipoTransacao Tipo { get; private set; }

    /// <summary>
    /// Chave estrangeira para a entidade Pessoa.
    /// </summary>
    public Guid PessoaId { get; private set; }

    /// <summary>
    /// Chave estrangeira para a entidade Categoria.
    /// </summary>
    public Guid CategoriaId { get; private set; }
    
    /// <summary>
    /// A data e hora em que a transação foi criada.
    /// </summary>
    public DateTime Data { get; private set; }

    /// <summary>
    /// A pessoa que realizou a transação.
    /// Propriedade de navegação para o Entity Framework Core.
    /// </summary>
    public virtual Pessoa Pessoa { get; private set; } = null!;

    /// <summary>
    /// A categoria à qual a transação pertence.
    /// Propriedade de navegação para o Entity Framework Core.
    /// </summary>
    public virtual Categoria Categoria { get; private set; } = null!;

    /// <summary>
    /// Construtor protegido para uso do Entity Framework Core.
    /// </summary>
    protected Transacao() { }

    /// <summary>
    /// Cria uma nova instância de Transacao.
    /// </summary>
    /// <param name="descricao">A descrição da transação.</param>
    /// <param name="valor">O valor da transação.</param>
    /// <param name="tipo">O tipo da transação (Receita ou Despesa).</param>
    /// <param name="pessoaId">O ID da pessoa associada.</param>
    /// <param name="categoriaId">O ID da categoria associada.</param>
    public Transacao(string descricao, decimal valor, TipoTransacao tipo, DateTime data, Pessoa pessoa, Categoria categoria)
    {
        Descricao = descricao;
        Valor = valor;
        Tipo = tipo;
        Data = data;
        Pessoa = pessoa;
        PessoaId = pessoa.Id;
        Categoria = categoria;
        CategoriaId = categoria.Id;
    }
}