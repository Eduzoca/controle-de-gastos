namespace ControleDeGastos.Application.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para a criação de uma nova pessoa.
/// </summary>
/// <param name="Nome">O nome da pessoa.</param>
/// <param name="Idade">A idade da pessoa.</param>
public record CriarPessoaDto(string Nome, int Idade);