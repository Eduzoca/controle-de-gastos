using ControleDeGastos.Application.DTOs;
using ControleDeGastos.Application.Validators;
using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;
using ControleDeGastos.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;

namespace ControleDeGastos.Tests.Application;

public class CriarTransacaoValidatorTests
{
    private readonly Mock<IPessoaRepository> _pessoaRepositoryMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepositoryMock;
    private readonly CriarTransacaoValidator _validator;

    public CriarTransacaoValidatorTests()
    {
        _pessoaRepositoryMock = new Mock<IPessoaRepository>();
        _categoriaRepositoryMock = new Mock<ICategoriaRepository>();

        _validator = new CriarTransacaoValidator(_pessoaRepositoryMock.Object, _categoriaRepositoryMock.Object);

        // Setup padrão para a categoria, para não quebrar os testes existentes
        var categoriaValida = new Categoria("Qualquer", TipoTransacao.Ambas);
        _categoriaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(categoriaValida);
    }

    [Fact]
    public async Task Deve_Falhar_Quando_MenorDeIdade_Tenta_Lancar_Receita()
    {
        // Arrange
        var menorDeIdade = new Pessoa("Menor", 17);
        var pessoaId = Guid.NewGuid();
        
        _pessoaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(pessoaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(menorDeIdade);

        // A categoria precisa ser compatível com receita para o teste focar na regra de idade
        var categoriaDeReceita = new Categoria("Salário", TipoTransacao.Receita);
        var categoriaId = Guid.NewGuid();
        _categoriaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(categoriaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(categoriaDeReceita);

        var dto = new CriarTransacaoDto(
            Descricao: "Mesada", 
            Valor: 100, 
            Tipo: TipoTransacao.Receita,
            PessoaId: pessoaId,
            CategoriaId: categoriaId
        );

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x)
              .WithErrorMessage("Menores de idade não podem registrar receitas, apenas despesas.");
    }

    [Fact]
    public async Task Deve_Passar_Quando_MenorDeIdade_Lanca_Despesa()
    {
        // Arrange
        var menorDeIdade = new Pessoa("Menor", 17);
        var pessoaId = Guid.NewGuid();

        _pessoaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(pessoaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(menorDeIdade);

        var categoriaDeDespesa = new Categoria("Lanche", TipoTransacao.Despesa);
        var categoriaId = Guid.NewGuid();
         _categoriaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(categoriaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(categoriaDeDespesa);

        var dto = new CriarTransacaoDto(
            "Lanche", 
            50, 
            TipoTransacao.Despesa,
            pessoaId, 
            categoriaId
        );

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Deve_Falhar_Quando_Valor_Negativo()
    {
        // Arrange
        var pessoaId = Guid.NewGuid();
        _pessoaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(pessoaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Pessoa("Adulto", 25));

        var dto = new CriarTransacaoDto("Teste", -10, TipoTransacao.Despesa, pessoaId, Guid.NewGuid());

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Valor)
              .WithErrorMessage("O valor da transação deve ser positivo.");
    }

    [Fact]
    public async Task Deve_Falhar_Quando_Categoria_Incompativel_Com_Tipo()
    {
        // Arrange
        var pessoaId = Guid.NewGuid();
        _pessoaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(pessoaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Pessoa("Adulto", 25));

        var categoriaId = Guid.NewGuid();
        var categoriaReceita = new Categoria("Investimento", TipoTransacao.Receita);
        _categoriaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(categoriaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(categoriaReceita);

        // Tentando lançar uma DESPESA em uma categoria de RECEITA
        var dto = new CriarTransacaoDto("Erro", 50, TipoTransacao.Despesa, pessoaId, categoriaId);

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CategoriaId)
              .WithErrorMessage($"A categoria '{categoriaReceita.Descricao}' não pode ser usada para transações do tipo '{TipoTransacao.Despesa}'.");
    }

    [Fact]
    public async Task Deve_Passar_Quando_Categoria_Eh_Ambas()
    {
        // Arrange
        var pessoaId = Guid.NewGuid();
        _pessoaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(pessoaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Pessoa("Adulto", 25));

        var categoriaId = Guid.NewGuid();
        var categoriaAmbas = new Categoria("Geral", TipoTransacao.Ambas);
        _categoriaRepositoryMock
            .Setup(r => r.ObterPorIdAsync(categoriaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(categoriaAmbas);

        // Categoria 'Ambas' aceita Despesa
        var dto = new CriarTransacaoDto("Ok", 50, TipoTransacao.Despesa, pessoaId, categoriaId);

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}