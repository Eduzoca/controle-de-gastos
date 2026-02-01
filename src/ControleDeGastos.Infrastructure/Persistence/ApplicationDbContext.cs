using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ControleDeGastos.Infrastructure.Persistence;

/// <summary>
/// O contexto do banco de dados para a aplicação, gerenciado pelo Entity Framework Core.
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Inicializa uma nova instância de ApplicationDbContext.
    /// </summary>
    /// <param name="options">As opções a serem usadas pelo DbContext.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    /// <summary>
    /// Conjunto de entidades de Pessoas.
    /// </summary>
    public DbSet<Pessoa> Pessoas { get; set; } = null!;

    /// <summary>
    /// Conjunto de entidades de Transações.
    /// </summary>
    public DbSet<Transacao> Transacoes { get; set; } = null!;

    /// <summary>
    /// Conjunto de entidades de Categorias.
    /// </summary>
    public DbSet<Categoria> Categorias { get; set; } = null!;

    /// <summary>
    /// Configura o modelo de dados para o contexto.
    /// Aplica todas as configurações de entidade (IEntityTypeConfiguration) do assembly atual.
    /// </summary>
    /// <param name="modelBuilder">O construtor que está sendo usado para construir o modelo.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

}