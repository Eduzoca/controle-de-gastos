using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;

namespace ControleDeGastos.Tests.Domain;

public class TransacaoTests
{
    [Fact]
    public void Deve_Criar_Transacao_Com_Sucesso()
    {
        // Arrange
        var pessoa = new Pessoa("Fulano", 30);
        var categoria = new Categoria("Alimentação", TipoTransacao.Despesa);

        // Act
        var transacao = new Transacao(
            "Compra no supermercado",
            150.75m,
            TipoTransacao.Despesa,
            DateTime.Now,
            pessoa,
            categoria
        );

        // Assert
        Assert.NotNull(transacao);
        Assert.Equal("Compra no supermercado", transacao.Descricao);
        Assert.Equal(150.75m, transacao.Valor);
        Assert.Equal(TipoTransacao.Despesa, transacao.Tipo);
        Assert.Equal(pessoa.Id, transacao.PessoaId);
        Assert.Equal(categoria.Id, transacao.CategoriaId);
    }
}