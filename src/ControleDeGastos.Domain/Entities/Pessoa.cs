using ControleDeGastos.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ControleDeGastos.Domain.Entities;

/// <summary>
/// Representa uma pessoa no sistema de controle de gastos.
/// </summary>
public class Pessoa : BaseEntity
{
    /// <summary>
    /// Nome completo da pessoa.
    /// </summary>
    [MaxLength(200)]
    public string Nome { get; private set; } = string.Empty;

    /// <summary>
    /// Idade da pessoa.
    /// </summary>
    public int Idade { get; private set; }

    /// <summary>
    /// Coleção de transações financeiras associadas a esta pessoa.
    /// Propriedade de navegação para o Entity Framework Core.
    /// A configuração de deleção em cascata é feita na camada de infraestrutura.
    /// </summary>
    public virtual ICollection<Transacao> Transacoes { get; private set; } = new List<Transacao>();

    /// <summary>
    /// Construtor protegido para uso do Entity Framework Core.
    /// </summary>
    protected Pessoa() { }

    /// <summary>
    /// Cria uma nova instância de Pessoa.
    /// </summary>
    /// <param name="nome">O nome da pessoa.</param>
    /// <param name="idade">A idade da pessoa.</param>
    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

    /// <summary>
    /// Atualiza os dados de uma pessoa existente.
    /// </summary>
    /// <param name="nome">O novo nome da pessoa.</param>
    /// <param name="idade">A nova idade da pessoa.</param>
    public void Atualizar(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }
    
    /// <summary>
    /// Verifica se a pessoa é menor de idade (menos de 18 anos).
    /// </summary>
    /// <returns>True se a pessoa for menor de 18 anos, caso contrário, false.</returns>
    public bool EhMenorDeIdade() => Idade < 18;
}