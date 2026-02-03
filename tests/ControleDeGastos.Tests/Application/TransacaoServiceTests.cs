using ControleDeGastos.Application.DTOs;
using ControleDeGastos.Application.Services;
using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;
using ControleDeGastos.Domain.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using Moq;

namespace ControleDeGastos.Tests.Application;

public class TransacaoServiceTests
{
    private readonly Mock<ITransacaoRepository> _transacaoRepoMock;
    private readonly Mock<IPessoaRepository> _pessoaRepoMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock;
    private readonly Mock<IValidator<CriarTransacaoDto>> _validatorMock;
    private readonly TransacaoService _service;

    public TransacaoServiceTests()
    {
        _transacaoRepoMock = new Mock<ITransacaoRepository>();
        _pessoaRepoMock = new Mock<IPessoaRepository>();
        _categoriaRepoMock = new Mock<ICategoriaRepository>();
        _validatorMock = new Mock<IValidator<CriarTransacaoDto>>();

        _service = new TransacaoService(
            _transacaoRepoMock.Object,
            _pessoaRepoMock.Object,
            _categoriaRepoMock.Object,
            _validatorMock.Object
        );
    }

    [Fact]
    public async Task CriarAsync_Deve_Chamar_Repositorio_Quando_Valido()
    {
        // Arrange
        var dto = new CriarTransacaoDto("Teste", 100, TipoTransacao.Despesa, Guid.NewGuid(), Guid.NewGuid());
        
        // Setup Validator para passar
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CriarTransacaoDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Setup Repositories
        _pessoaRepoMock
            .Setup(r => r.ObterPorIdAsync(dto.PessoaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Pessoa("Teste", 20));
        
        _categoriaRepoMock
            .Setup(r => r.ObterPorIdAsync(dto.CategoriaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Categoria("Teste", TipoTransacao.Despesa));

        // Act
        await _service.CriarAsync(dto, CancellationToken.None);

        // Assert
        _transacaoRepoMock.Verify(r => r.AdicionarAsync(It.IsAny<Transacao>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CriarAsync_Deve_Lancar_Excecao_Quando_Invalido()
    {
        // Arrange
        var dto = new CriarTransacaoDto("Teste", 100, TipoTransacao.Despesa, Guid.NewGuid(), Guid.NewGuid());

        // Setup Validator para falhar
        var validationFailure = new ValidationFailure("Prop", "Erro");
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CriarTransacaoDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(new[] { validationFailure }));

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => _service.CriarAsync(dto, CancellationToken.None));
        
        // Verifica que o repositório NUNCA foi chamado
        _transacaoRepoMock.Verify(r => r.AdicionarAsync(It.IsAny<Transacao>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
