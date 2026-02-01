using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Interfaces;
using ControleDeGastos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ControleDeGastos.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Categoria, responsável pela manipulação de dados de categorias no banco de dados.
/// </summary>
public class CategoriaRepository : ICategoriaRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa uma nova instância do repositório de Categoria.
    /// </summary>
    /// <param name="context">O contexto do banco de dados.</param>
    public CategoriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task AdicionarAsync(Categoria categoria, CancellationToken cancellationToken)
    {
        await _context.Categorias.AddAsync(categoria, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Categoria>> ListarTodasAsync(CancellationToken cancellationToken)
    {
        return await _context.Categorias.AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Categorias.FindAsync(new object[] { id }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task AtualizarAsync(Categoria categoria, CancellationToken cancellationToken)
    {
        _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeletarAsync(Categoria categoria, CancellationToken cancellationToken)
    {
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync(cancellationToken);
    }
    
    /// <inheritdoc />
    public async Task<IEnumerable<Categoria>> ListarTodasComTransacoesAsync(CancellationToken cancellationToken)
    {
        return await _context.Categorias
            .AsNoTracking()
            .Include(c => c.Transacoes) // Inclui as transações associadas para cálculos de relatório.
            .ToListAsync(cancellationToken);
    }
}