using ControleDeGastos.Application.Interfaces;
using ControleDeGastos.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ControleDeGastos.Application;

/// <summary>
/// Classe de extensão para configurar a injeção de dependência da camada de Aplicação.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços da camada de aplicação ao contêiner de DI.
    /// </summary>
    /// <param name="services">A coleção de serviços.</param>
    /// <returns>A mesma coleção de serviços para encadeamento.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddScoped<ITransacaoService, TransacaoService>();

        return services;
    }
}