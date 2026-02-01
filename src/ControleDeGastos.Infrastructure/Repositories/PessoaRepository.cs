using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Interfaces;
using ControleDeGastos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ControleDeGastos.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Pessoa, responsável pela manipulação de dados de pessoas no banco de dados.
/// </summary>
public class PessoaRepository : IPessoaRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa uma nova instância do repositório de Pessoa.
    /// </summary>
    /// <param name="context">O contexto do banco de dados.</param>
    public PessoaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Pessoa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Pessoas.FindAsync(new object[] { id }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Pessoa>> ListarTodasComTransacoesAsync(CancellationToken cancellationToken)
    {
        // AsNoTracking é usado para otimizar a consulta, pois os dados são apenas para leitura.
        return await _context.Pessoas
            .AsNoTracking()
            .Include(p => p.Transacoes)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Pessoa>> ListarTodasAsync(CancellationToken cancellationToken)
    {
        return await _context.Pessoas.AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task AdicionarAsync(Pessoa pessoa, CancellationToken cancellationToken)
    {
        await _context.Pessoas.AddAsync(pessoa, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeletarAsync(Pessoa pessoa, CancellationToken cancellationToken)
    {
        _context.Pessoas.Remove(pessoa);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task AtualizarAsync(Pessoa pessoa, CancellationToken cancellationToken)
    {
        _context.Pessoas.Update(pessoa);
        await _context.SaveChangesAsync(cancellationToken);
    }
}