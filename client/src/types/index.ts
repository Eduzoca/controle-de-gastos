/**
 * Objeto constante que simula um enum para os tipos de transação,
 * garantindo consistência entre o front-end e o back-end.
 */
export const TipoTransacao = {
  Despesa: 0,
  Receita: 1,
  Ambas: 2,
} as const;

/**
 * Tipo derivado das chaves do objeto TipoTransacao.
 * Representa os valores possíveis para um tipo de transação (0, 1, ou 2).
 */
export type TipoTransacao = typeof TipoTransacao[keyof typeof TipoTransacao];

/**
 * Representa a entidade Pessoa.
 */
export interface Pessoa {
  id: string;
  nome: string;
  idade: number;
}

/**
 * Representa a entidade Categoria.
 */
export interface Categoria {
  id: string;
  descricao: string;
  finalidade: TipoTransacao;
}

/**
 * Representa a entidade Transacao, usada principalmente para criação.
 */
export interface Transacao {
  id: string;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  data: string;
  pessoaId: string;
  categoriaId: string;
  pessoa?: Pessoa;
  categoria?: Categoria;
}

/**
 * Representa os dados detalhados de uma transação para exibição no histórico.
 */
export interface TransacaoDetalhe {
  id: string;
  descricao: string;
  valor: number;
  tipo: string; // "Receita" ou "Despesa"
  data: string;
  pessoaNome: string;
  categoriaDescricao: string;
}

/**
 * Representa o resumo financeiro de uma única pessoa.
 */
export interface ResumoPessoa {
  id: string;
  nome: string;
  idade: number;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

/**
 * Representa o relatório financeiro geral, consolidando os resumos de todas as pessoas.
 */
export interface RelatorioGeralPessoas {
  pessoas: ResumoPessoa[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}

/**
 * Representa o resumo financeiro de uma única categoria.
 */
export interface ResumoCategoria {
  id: string;
  descricao: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

/**
 * Representa o relatório financeiro geral, consolidando os resumos de todas as categorias.
 */
export interface RelatorioGeralCategorias {
  categorias: ResumoCategoria[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}