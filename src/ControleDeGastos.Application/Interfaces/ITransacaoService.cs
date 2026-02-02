using ControleDeGastos.Application.DTOs;

namespace ControleDeGastos.Application.Interfaces;

/// <summary>
/// Define o contrato para o serviço de transações.
/// </summary>
public interface ITransacaoService
{
    /// <summary>
    /// Cria uma nova transação no sistema.
    /// </summary>
    /// <param name="dto">O DTO (Data Transfer Object) contendo os dados para a nova transação.</param>
    /// <param name="cancellationToken">O token para monitorar solicitações de cancelamento.</param>
    /// <returns>O ID da transação recém-criada.</returns>
    Task<Guid> CriarAsync(CriarTransacaoDto dto, CancellationToken cancellationToken);
}