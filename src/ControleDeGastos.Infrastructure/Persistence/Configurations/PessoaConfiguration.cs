using ControleDeGastos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleDeGastos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração da entidade Pessoa para o Entity Framework Core.
/// Define o mapeamento da entidade para o banco de dados.
/// </summary>
public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
{
    /// <summary>
    /// Configura a entidade Pessoa.
    /// </summary>
    /// <param name="builder">O construtor de tipo de entidade usado para configurar a entidade.</param>
    public void Configure(EntityTypeBuilder<Pessoa> builder)
    {
        // Define a chave primária
        builder.HasKey(p => p.Id);

        // Configura a propriedade Nome
        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(200); // Requisito de negócio: Nome com no máximo 200 caracteres.

        // Configura a propriedade Idade
        builder.Property(p => p.Idade)
            .IsRequired();
    }
}