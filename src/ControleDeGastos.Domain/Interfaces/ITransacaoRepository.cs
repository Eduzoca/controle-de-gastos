using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;

namespace ControleDeGastos.Domain.Interfaces;

/// <summary>
/// Define o contrato para o repositório de Transacao, especificando os métodos de acesso a dados.
/// </summary>
public interface ITransacaoRepository
{
    /// <summary>
    /// Adiciona uma nova transação ao repositório.
    /// </summary>
    /// <param name="transacao">A entidade Transacao a ser adicionada.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    Task AdicionarAsync(Transacao transacao, CancellationToken cancellationToken);

    /// <summary>
    /// Lista todas as transações de uma pessoa específica.
    /// </summary>
    /// <param name="pessoaId">O ID da pessoa cujas transações serão listadas.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Uma coleção de transações da pessoa especificada.</returns>
    Task<IEnumerable<Transacao>> ListarPorPessoaAsync(Guid pessoaId, CancellationToken cancellationToken);

    /// <summary>
    /// Lista todas as transações com detalhes e filtros opcionais.
    /// </summary>
    /// <param name="pessoaId">Filtra transações por ID de pessoa (opcional).</param>
    /// <param name="tipo">Filtra transações por tipo (Receita/Despesa) (opcional).</param>
    /// <param name="categoriaId">Filtra transações por ID de categoria (opcional).</param>
    /// <param name="termoBusca">Filtra transações pela descrição contendo o termo (opcional).</param>
    /// <param name="dataInicio">Data inicial do período (opcional).</param>
    /// <param name="dataFim">Data final do período (opcional).</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Uma coleção de transações que correspondem aos filtros fornecidos.</returns>
    Task<IEnumerable<Transacao>> ListarTodasComDetalhesAsync(
        Guid? pessoaId, 
        TipoTransacao? tipo, 
        Guid? categoriaId, 
        string? termoBusca, 
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken cancellationToken);
}