using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;

namespace ControleDeGastos.Tests.Domain;

public class CategoriaTests
{
    [Fact]
    public void Deve_Criar_Categoria_Corretamente()
    {
        // Arrange & Act
        var categoria = new Categoria("Alimentação", TipoTransacao.Despesa);

        // Assert
        Assert.NotNull(categoria);
        Assert.NotEqual(Guid.Empty, categoria.Id);
        Assert.Equal("Alimentação", categoria.Descricao);
        Assert.Equal(TipoTransacao.Despesa, categoria.Finalidade);
    }

    [Fact]
    public void Deve_Atualizar_Categoria_Corretamente()
    {
        // Arrange
        var categoria = new Categoria("Antiga", TipoTransacao.Receita);

        // Act
        categoria.Atualizar("Nova", TipoTransacao.Ambas);

        // Assert
        Assert.Equal("Nova", categoria.Descricao);
        Assert.Equal(TipoTransacao.Ambas, categoria.Finalidade);
    }
}
