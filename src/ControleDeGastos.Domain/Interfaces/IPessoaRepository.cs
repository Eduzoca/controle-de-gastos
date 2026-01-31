using ControleDeGastos.Domain.Entities;

namespace ControleDeGastos.Domain.Interfaces;

/// <summary>
/// Define o contrato para o repositório de Pessoa, especificando os métodos de acesso a dados.
/// </summary>
public interface IPessoaRepository
{
    /// <summary>
    /// Adiciona uma nova pessoa ao repositório.
    /// </summary>
    /// <param name="pessoa">A entidade Pessoa a ser adicionada.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    Task AdicionarAsync(Pessoa pessoa, CancellationToken cancellationToken);

    /// <summary>
    /// Lista todas as pessoas, incluindo suas transações associadas.
    /// </summary>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Uma coleção de pessoas com suas transações.</returns>
    Task<IEnumerable<Pessoa>> ListarTodasComTransacoesAsync(CancellationToken cancellationToken);
    
    /// <summary>
    /// Lista todas as pessoas cadastradas (sem incluir transações).
    /// </summary>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Uma coleção de todas as pessoas.</returns>
    Task<IEnumerable<Pessoa>> ListarTodasAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Obtém uma pessoa pelo seu ID.
    /// </summary>
    /// <param name="id">O ID da pessoa a ser buscada.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>A entidade Pessoa correspondente ao ID, ou nulo se não for encontrada.</returns>
    Task<Pessoa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Atualiza uma pessoa existente no repositório.
    /// </summary>
    /// <param name="pessoa">A entidade Pessoa com os dados atualizados.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    Task AtualizarAsync(Pessoa pessoa, CancellationToken cancellationToken);
    
    /// <summary>
    /// Deleta uma pessoa do repositório. A implementação deve garantir que as transações associadas também sejam removidas.
    /// </summary>
    /// <param name="pessoa">A entidade Pessoa a ser deletada.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    Task DeletarAsync(Pessoa pessoa, CancellationToken cancellationToken);
}