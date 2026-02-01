using ControleDeGastos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleDeGastos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração da entidade Categoria para o Entity Framework Core.
/// Define o mapeamento da entidade para o banco de dados.
/// </summary>
public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    /// <summary>
    /// Configura a entidade Categoria.
    /// </summary>
    /// <param name="builder">O construtor de tipo de entidade usado para configurar a entidade.</param>
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        // Define a chave primária
        builder.HasKey(c => c.Id);

        // Configura a propriedade Descricao
        builder.Property(c => c.Descricao)
            .IsRequired()
            .HasMaxLength(400); // Requisito de negócio: Descrição com no máximo 400 caracteres.

        // Configura a propriedade Finalidade
        builder.Property(c => c.Finalidade)
            .IsRequired();
    }
}