using ControleDeGastos.Application.DTOs;
using ControleDeGastos.Domain.Enums;
using ControleDeGastos.Domain.Interfaces;
using FluentValidation;

namespace ControleDeGastos.Application.Validators;

/// <summary>
/// Validador para o DTO de criação de transação, utilizando FluentValidation.
/// Centraliza todas as regras de negócio para a criação de uma transação.
/// </summary>
public class CriarTransacaoValidator : AbstractValidator<CriarTransacaoDto>
{
    /// <summary>
    /// Inicializa uma nova instância do validador.
    /// </summary>
    /// <param name="pessoaRepository">O repositório de pessoas, para validar a existência e regras de idade.</param>
    /// <param name="categoriaRepository">O repositório de categorias, para validar a existência e regras de finalidade.</param>
    public CriarTransacaoValidator(IPessoaRepository pessoaRepository, ICategoriaRepository categoriaRepository)
    {
        RuleFor(x => x.Descricao)
            .NotEmpty().WithMessage("A descrição é obrigatória.")
            .MaximumLength(400).WithMessage("A descrição não pode exceder 400 caracteres.");

        RuleFor(x => x.Valor)
            .GreaterThan(0).WithMessage("O valor da transação deve ser positivo.");

        RuleFor(x => x.Tipo)
            .Must(tipo => tipo == TipoTransacao.Receita || tipo == TipoTransacao.Despesa)
            .WithMessage("O tipo da transação deve ser Receita ou Despesa.");

        RuleFor(x => x.PessoaId)
            .NotEmpty().WithMessage("O ID da pessoa é obrigatório.")
            .MustAsync(async (pessoaId, cancellationToken) => 
                await pessoaRepository.ObterPorIdAsync(pessoaId, cancellationToken) != null)
            .WithMessage("A pessoa informada não foi encontrada.");

        RuleFor(x => x.CategoriaId)
            .NotEmpty().WithMessage("O ID da categoria é obrigatório.")
            .MustAsync(async (categoriaId, cancellationToken) => 
                await categoriaRepository.ObterPorIdAsync(categoriaId, cancellationToken) != null)
            .WithMessage("A categoria informada não foi encontrada.");

        RuleFor(x => x)
            .CustomAsync(async (dto, context, cancellationToken) =>
            {
                var pessoa = await pessoaRepository.ObterPorIdAsync(dto.PessoaId, cancellationToken);
                if (pessoa == null) return;

                // REGRA DE NEGÓCIO: Menores de 18 anos só podem registrar despesas.
                if (pessoa.EhMenorDeIdade() && dto.Tipo == TipoTransacao.Receita)
                {
                    context.AddFailure(nameof(dto.Tipo), "Menores de idade não podem registrar receitas, apenas despesas.");
                }

                var categoria = await categoriaRepository.ObterPorIdAsync(dto.CategoriaId, cancellationToken);
                if (categoria == null) return;

                // REGRA DE NEGÓCIO: A categoria deve ser compatível com o tipo da transação (Receita/Despesa).
                if (categoria.Finalidade != TipoTransacao.Ambas && categoria.Finalidade != dto.Tipo)
                {
                    context.AddFailure(nameof(dto.CategoriaId), $"A categoria '{categoria.Descricao}' não pode ser usada para transações do tipo '{dto.Tipo}'.");
                }
            });
    }
}