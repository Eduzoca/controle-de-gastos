using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Interfaces;
using ControleDeGastos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ControleDeGastos.Domain.Enums;

namespace ControleDeGastos.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Transacao, responsável pela manipulação de dados de transações no banco de dados.
/// </summary>
public class TransacaoRepository : ITransacaoRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa uma nova instância do repositório de Transacao.
    /// </summary>
    /// <param name="context">O contexto do banco de dados.</param>
    public TransacaoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task AdicionarAsync(Transacao transacao, CancellationToken cancellationToken)
    {
        await _context.Transacoes.AddAsync(transacao, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Transacao>> ListarPorPessoaAsync(Guid pessoaId, CancellationToken cancellationToken)
    {
        return await _context.Transacoes
            .AsNoTracking()
            .Where(t => t.PessoaId == pessoaId)
            .Include(t => t.Categoria)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Transacao>> ListarTodasComDetalhesAsync(
        Guid? pessoaId, 
        TipoTransacao? tipo, 
        Guid? categoriaId, 
        string? termoBusca, 
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken cancellationToken)
    {
        var query = _context.Transacoes
            .AsNoTracking()
            .Include(t => t.Pessoa)
            .Include(t => t.Categoria)
            .AsQueryable();

        // Filtro por Pessoa
        if (pessoaId.HasValue)
        {
            query = query.Where(t => t.PessoaId == pessoaId.Value);
        }

        // Filtro por Tipo (Receita/Despesa)
        if (tipo.HasValue)
        {
            query = query.Where(t => t.Tipo == tipo.Value);
        }

        // Filtro por Categoria
        if (categoriaId.HasValue)
        {
            query = query.Where(t => t.CategoriaId == categoriaId.Value);
        }

        // Filtro por Texto na Descrição (case-insensitive)
        if (!string.IsNullOrWhiteSpace(termoBusca))
        {
            query = query.Where(t => t.Descricao.ToLower().Contains(termoBusca.ToLower()));
        }

        // Filtro por Data Inicio
        if (dataInicio.HasValue)
        {
            query = query.Where(t => t.Data >= dataInicio.Value);
        }

        // Filtro por Data Fim
        if (dataFim.HasValue)
        {
            query = query.Where(t => t.Data <= dataFim.Value);
        }

        return await query
            .OrderByDescending(t => t.Data)
            .ToListAsync(cancellationToken);
    }
}