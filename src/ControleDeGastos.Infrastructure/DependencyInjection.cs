using ControleDeGastos.Domain.Interfaces;
using ControleDeGastos.Infrastructure.Persistence;
using ControleDeGastos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ControleDeGastos.Infrastructure;

/// <summary>
/// Classe de extensão para configurar a injeção de dependência da camada de Infraestrutura.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços da camada de infraestrutura ao contêiner de DI.
    /// </summary>
    /// <param name="services">A coleção de serviços.</param>
    /// <param name="configuration">A configuração da aplicação.</param>
    /// <returns>A mesma coleção de serviços para encadeamento.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configura o DbContext para usar SQLite com a string de conexão padrão.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Registra as implementações dos repositórios com um ciclo de vida "Scoped".
        // Isso significa que uma nova instância será criada para cada requisição HTTP.
        services.AddScoped<IPessoaRepository, PessoaRepository>();
        services.AddScoped<ITransacaoRepository, TransacaoRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();

        return services;
    }
}