using ControleDeGastos.Domain.Enums;

namespace ControleDeGastos.Application.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para a criação de uma nova categoria.
/// </summary>
/// <param name="Descricao">A descrição da categoria.</param>
/// <param name="Finalidade">A finalidade da categoria (Receita, Despesa ou Ambas).</param>
public record CriarCategoriaDto(string Descricao, TipoTransacao Finalidade);