using ControleDeGastos.Domain.Entities;

namespace ControleDeGastos.Tests.Domain;

public class PessoaTests
{
    [Fact]
    public void Deve_Criar_Pessoa_Corretamente()
    {
        // Arrange & Act
        var pessoa = new Pessoa("Eduardo", 30);

        // Assert
        Assert.NotNull(pessoa);
        Assert.NotEqual(Guid.Empty, pessoa.Id);
        Assert.Equal("Eduardo", pessoa.Nome);
        Assert.Equal(30, pessoa.Idade);
    }

    [Theory]
    [InlineData(17, true)]
    [InlineData(18, false)]
    [InlineData(25, false)]
    public void Deve_Verificar_Maioridade_Corretamente(int idade, bool esperadoMenor)
    {
        // Arrange
        var pessoa = new Pessoa("Teste", idade);

        // Act
        var ehMenor = pessoa.EhMenorDeIdade();

        // Assert
        Assert.Equal(esperadoMenor, ehMenor);
    }
}
