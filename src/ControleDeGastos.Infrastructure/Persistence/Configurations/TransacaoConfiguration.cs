using ControleDeGastos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleDeGastos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração da entidade Transacao para o Entity Framework Core.
/// Define o mapeamento da entidade para o banco de dados.
/// </summary>
public class TransacaoConfiguration : IEntityTypeConfiguration<Transacao>
{
    /// <summary>
    /// Configura a entidade Transacao.
    /// </summary>
    /// <param name="builder">O construtor de tipo de entidade usado para configurar a entidade.</param>
    public void Configure(EntityTypeBuilder<Transacao> builder)
    {
        // Define a chave primária
        builder.HasKey(t => t.Id);

        // Configura a propriedade Descricao
        builder.Property(t => t.Descricao)
            .IsRequired()
            .HasMaxLength(400);

        // Configura a propriedade Valor para representar dinheiro
        builder.Property(t => t.Valor)
            .IsRequired()
            .HasPrecision(18, 2);

        // Configura a propriedade Tipo
        builder.Property(t => t.Tipo)
            .IsRequired();

        // Configura o relacionamento com Categoria (Restrict: Preserva histórico financeiro)
        builder.HasOne(t => t.Categoria)
            .WithMany(c => c.Transacoes)
            .HasForeignKey(t => t.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configura o relacionamento com Pessoa (Cascade: Requisito de negócio)
        builder.HasOne(t => t.Pessoa)
            .WithMany(p => p.Transacoes)
            .HasForeignKey(t => t.PessoaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}