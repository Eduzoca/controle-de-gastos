using ControleDeGastos.Domain.Entities;

namespace ControleDeGastos.Domain.Interfaces;

/// <summary>
/// Define o contrato para o repositório de Categoria, especificando os métodos de acesso a dados.
/// </summary>
public interface ICategoriaRepository
{
    /// <summary>
    /// Obtém uma categoria pelo seu ID.
    /// </summary>
    /// <param name="id">O ID da categoria a ser buscada.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>A entidade Categoria correspondente ao ID, ou nulo se não for encontrada.</returns>
    Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Lista todas as categorias cadastradas.
    /// </summary>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Uma coleção de todas as categorias.</returns>
    Task<IEnumerable<Categoria>> ListarTodasAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Lista todas as categorias, incluindo suas transações associadas.
    /// </summary>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Uma coleção de categorias com suas transações.</returns>
    Task<IEnumerable<Categoria>> ListarTodasComTransacoesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Adiciona uma nova categoria ao repositório.
    /// </summary>
    /// <param name="categoria">A entidade Categoria a ser adicionada.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    Task AdicionarAsync(Categoria categoria, CancellationToken cancellationToken);

    /// <summary>
    /// Atualiza uma categoria existente no repositório.
    /// </summary>
    /// <param name="categoria">A entidade Categoria com os dados atualizados.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    Task AtualizarAsync(Categoria categoria, CancellationToken cancellationToken);

    /// <summary>
    /// Deleta uma categoria do repositório.
    /// </summary>
    /// <param name="categoria">A entidade Categoria a ser deletada.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    Task DeletarAsync(Categoria categoria, CancellationToken cancellationToken);
}