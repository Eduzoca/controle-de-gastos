using ControleDeGastos.Domain.Entities;
using ControleDeGastos.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ControleDeGastos.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Verifica se já existem dados no banco
        if (await context.Pessoas.AnyAsync())
        {
            return; // O banco já foi populado, não faz nada
        }

        // 1. Criar Categorias
        var catSalario = new Categoria("Salário", TipoTransacao.Receita);
        var catInvestimentos = new Categoria("Rendimentos de Investimentos", TipoTransacao.Receita);
        var catVendas = new Categoria("Vendas Online", TipoTransacao.Receita);
        
        var catAlimentacao = new Categoria("Alimentação", TipoTransacao.Despesa);
        var catTransporte = new Categoria("Transporte", TipoTransacao.Despesa);
        var catMoradia = new Categoria("Moradia", TipoTransacao.Despesa);
        var catSaude = new Categoria("Saúde", TipoTransacao.Despesa);
        var catEducacao = new Categoria("Educação", TipoTransacao.Despesa);
        var catLazer = new Categoria("Lazer", TipoTransacao.Despesa);
        
        var catOutros = new Categoria("Outros", TipoTransacao.Ambas);

        await context.Categorias.AddRangeAsync(
            catSalario, catInvestimentos, catVendas,
            catAlimentacao, catTransporte, catMoradia, catSaude, catEducacao, catLazer,
            catOutros
        );

        // 2. Criar Pessoas
        var joao = new Pessoa("João Silva", 35);
        var maria = new Pessoa("Maria Oliveira", 28);
        var roberto = new Pessoa("Roberto Santos (Aposentado)", 72);
        var ana = new Pessoa("Ana Costa (Estudante)", 20);
        var pedrinho = new Pessoa("Pedrinho (Filho)", 12); // Menor de idade
        var lucas = new Pessoa("Lucas (Filho Caçula)", 8); // Menor de idade

        await context.Pessoas.AddRangeAsync(joao, maria, roberto, ana, pedrinho, lucas);

        // 3. Criar Transações Iniciais
        var transacoes = new List<Transacao>();

        // João (Provedor principal)
        transacoes.Add(new Transacao("Salário Mensal", 6500m, TipoTransacao.Receita, DateTime.Now.AddDays(-28), joao, catSalario));
        transacoes.Add(new Transacao("Aluguel", 2200m, TipoTransacao.Despesa, DateTime.Now.AddDays(-25), joao, catMoradia));
        transacoes.Add(new Transacao("Conta de Luz", 350.50m, TipoTransacao.Despesa, DateTime.Now.AddDays(-20), joao, catMoradia));
        transacoes.Add(new Transacao("Supermercado Mensal", 1200m, TipoTransacao.Despesa, DateTime.Now.AddDays(-15), joao, catAlimentacao));
        transacoes.Add(new Transacao("Combustível", 250m, TipoTransacao.Despesa, DateTime.Now.AddDays(-10), joao, catTransporte));
        transacoes.Add(new Transacao("Jantar em Família", 320m, TipoTransacao.Despesa, DateTime.Now.AddDays(-2), joao, catLazer));

        // Maria (Freelancer)
        transacoes.Add(new Transacao("Projeto Web Design", 3200m, TipoTransacao.Receita, DateTime.Now.AddDays(-20), maria, catSalario));
        transacoes.Add(new Transacao("Venda de Artesanato", 450m, TipoTransacao.Receita, DateTime.Now.AddDays(-12), maria, catVendas));
        transacoes.Add(new Transacao("Academia", 120m, TipoTransacao.Despesa, DateTime.Now.AddDays(-25), maria, catSaude));
        transacoes.Add(new Transacao("Uber para Reunião", 45.90m, TipoTransacao.Despesa, DateTime.Now.AddDays(-18), maria, catTransporte));
        transacoes.Add(new Transacao("Farmácia", 85.50m, TipoTransacao.Despesa, DateTime.Now.AddDays(-5), maria, catSaude));
        transacoes.Add(new Transacao("Curso Online de UX", 599.90m, TipoTransacao.Despesa, DateTime.Now.AddDays(-2), maria, catEducacao));

        // Roberto (Aposentado)
        transacoes.Add(new Transacao("Aposentadoria", 4100m, TipoTransacao.Receita, DateTime.Now.AddDays(-28), roberto, catSalario));
        transacoes.Add(new Transacao("Rendimentos Tesouro Direto", 850.20m, TipoTransacao.Receita, DateTime.Now.AddDays(-15), roberto, catInvestimentos));
        transacoes.Add(new Transacao("Plano de Saúde", 1200m, TipoTransacao.Despesa, DateTime.Now.AddDays(-26), roberto, catSaude));
        transacoes.Add(new Transacao("Presente para Netos", 300m, TipoTransacao.Despesa, DateTime.Now.AddDays(-10), roberto, catOutros));
        transacoes.Add(new Transacao("Manutenção do Carro", 650m, TipoTransacao.Despesa, DateTime.Now.AddDays(-5), roberto, catTransporte));

        // Ana (Estudante Universitária)
        transacoes.Add(new Transacao("Bolsa de Estágio", 1500m, TipoTransacao.Receita, DateTime.Now.AddDays(-28), ana, catSalario));
        transacoes.Add(new Transacao("Mensalidade Faculdade", 850m, TipoTransacao.Despesa, DateTime.Now.AddDays(-27), ana, catEducacao));
        transacoes.Add(new Transacao("Livros Técnicos", 220m, TipoTransacao.Despesa, DateTime.Now.AddDays(-15), ana, catEducacao));
        transacoes.Add(new Transacao("Cinema com Amigos", 60m, TipoTransacao.Despesa, DateTime.Now.AddDays(-3), ana, catLazer));
        transacoes.Add(new Transacao("Lanche na Faculdade", 25.50m, TipoTransacao.Despesa, DateTime.Now.AddDays(-1), ana, catAlimentacao));

        // Pedrinho (Menor - 12 anos)
        transacoes.Add(new Transacao("Material Escolar", 150m, TipoTransacao.Despesa, DateTime.Now.AddDays(-20), pedrinho, catEducacao));
        transacoes.Add(new Transacao("Jogo de Videogame", 250m, TipoTransacao.Despesa, DateTime.Now.AddDays(-10), pedrinho, catLazer));
        transacoes.Add(new Transacao("Lanche da Escola", 20m, TipoTransacao.Despesa, DateTime.Now.AddDays(-2), pedrinho, catAlimentacao));

        // Lucas (Menor - 8 anos)
        transacoes.Add(new Transacao("Consulta Pediatra", 300m, TipoTransacao.Despesa, DateTime.Now.AddDays(-15), lucas, catSaude));
        transacoes.Add(new Transacao("Brinquedo Novo", 120m, TipoTransacao.Despesa, DateTime.Now.AddDays(-5), lucas, catLazer));

        await context.Transacoes.AddRangeAsync(transacoes);
        await context.SaveChangesAsync();
    }
}