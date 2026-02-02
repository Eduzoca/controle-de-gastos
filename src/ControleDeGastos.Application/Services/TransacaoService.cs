using ControleDeGastos.Application.DTOs;
using ControleDeGastos.Application.Interfaces;
using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Interfaces;
using FluentValidation;

namespace ControleDeGastos.Application.Services;

/// <summary>
/// Implementação do serviço de transações, responsável por orquestrar a criação de transações.
/// </summary>
public class TransacaoService : ITransacaoService
{
    private readonly ITransacaoRepository _transacaoRepo;
    private readonly IPessoaRepository _pessoaRepo;
    private readonly ICategoriaRepository _categoriaRepo;
    private readonly IValidator<CriarTransacaoDto> _validator;

    /// <summary>
    /// Inicializa uma nova instância do serviço de transação.
    /// </summary>
    /// <param name="transacaoRepo">O repositório de transações.</param>
    /// <param name="pessoaRepo">O repositório de pessoas.</param>
    /// <param name="categoriaRepo">O repositório de categorias.</param>
    /// <param name="validator">O validador de regras de negócio da transação.</param>
    public TransacaoService(
        ITransacaoRepository transacaoRepo, 
        IPessoaRepository pessoaRepo, 
        ICategoriaRepository categoriaRepo,
        IValidator<CriarTransacaoDto> validator)
    {
        _transacaoRepo = transacaoRepo;
        _pessoaRepo = pessoaRepo;
        _categoriaRepo = categoriaRepo;
        _validator = validator;
    }

    /// <summary>
    /// Cria uma nova transação com base nos dados fornecidos.
    /// Assume que o DTO já foi validado pelo FluentValidation.
    /// </summary>
    /// <param name="dto">O DTO com os dados da transação.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>O ID da transação recém-criada.</returns>
    public async Task<Guid> CriarAsync(CriarTransacaoDto dto, CancellationToken cancellationToken)
    {
        // Executa a validação das regras de negócio (Idade, Tipo de Categoria, Valor Positivo)
        await _validator.ValidateAndThrowAsync(dto, cancellationToken);

        var pessoa = await _pessoaRepo.ObterPorIdAsync(dto.PessoaId, cancellationToken) ?? throw new Exception("Pessoa não encontrada.");
        var categoria = await _categoriaRepo.ObterPorIdAsync(dto.CategoriaId, cancellationToken) ?? throw new Exception("Categoria não encontrada.");

        var transacao = new Transacao(
            dto.Descricao,
            dto.Valor,
            dto.Tipo,
            DateTime.Now,
            pessoa,
            categoria
        );

        await _transacaoRepo.AdicionarAsync(transacao, cancellationToken);
        
        return transacao.Id;
    }
}