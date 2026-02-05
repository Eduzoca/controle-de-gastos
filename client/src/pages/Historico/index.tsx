import { useEffect, useState } from "react";
import styled from "styled-components";
import { useSearchParams } from "react-router-dom";
import api from "../../services/api";
import { formatCurrency } from "../../utils/format";
import { TipoTransacao } from "../../types";
import type { ResumoPessoa, Categoria } from "../../types";
import { Calendar, Search, Filter } from "lucide-react";

const Container = styled.div`
  margin-top: 2rem;
`;

const Header = styled.div`
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.5rem;
  flex-wrap: wrap;
  gap: 1rem;
`;

const Title = styled.h2`
  color: var(--title);
  margin: 0;
`;

const FiltersContainer = styled.div`
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 1rem;
  background: white;
  padding: 1.5rem;
  border-radius: 0.5rem;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
  margin-bottom: 2rem;

  @media (max-width: 768px) {
    grid-template-columns: 1fr;
  }
`;

const FilterGroup = styled.div`
  display: flex;
  flex-direction: column;
  gap: 0.5rem;

  label {
    font-size: 0.875rem;
    font-weight: 500;
    color: var(--secondary);
  }

  select,
  input {
    padding: 0.6rem;
    border: 1px solid var(--border);
    border-radius: 0.375rem;
    background: white;
    width: 100%;
    outline: none;
    &:focus {
      border-color: var(--primary);
      box-shadow: 0 0 0 3px rgba(79, 70, 229, 0.1);
    }
  }
`;

const Table = styled.table`
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  background: var(--surface);
  border-radius: 0.5rem;
  border: 1px solid var(--border);
  overflow: hidden;

  th {
    background: #f8fafc;
    color: var(--secondary);
    font-weight: 600;
    font-size: 0.75rem;
    text-transform: uppercase;
    letter-spacing: 0.05em;
    padding: 1rem 1.5rem;
    text-align: left;
    border-bottom: 1px solid var(--border);
  }
  td {
    padding: 1rem 1.5rem;
    color: var(--text);
    border-bottom: 1px solid var(--border);
    &:last-child {
      border-bottom: none;
    }
  }
`;
const Badge = styled.span<{ $type: string }>`
  background: ${(props) => (props.$type === "Receita" ? "#dcfce7" : "#fee2e2")};
  color: ${(props) => (props.$type === "Receita" ? "#166534" : "#991b1b")};
  padding: 0.25rem 0.75rem;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
`;
const ValorText = styled.span<{ $type: string }>`
  color: ${(props) =>
    props.$type === "Receita" ? "var(--success)" : "var(--danger)"};
  font-weight: 600;
`;

const LoadingContainer = styled.div`
  display: flex;
  justify-content: center;
  align-items: center;
  height: 50vh;
  font-size: 1.25rem;
  color: var(--secondary);
`;

interface HistoricoItem {
  id: string;
  descricao: string;
  valor: number;
  tipo: string;
  data: string; // <--- Novo campo
  pessoaNome: string;
  categoriaDescricao: string;
}

/**
 * Página de Histórico de Transações.
 * Permite visualizar e filtrar lançamentos por pessoa, tipo, categoria e descrição.
 */
export function Historico() {
  const [transacoes, setTransacoes] = useState<HistoricoItem[]>([]);
  const [pessoas, setPessoas] = useState<ResumoPessoa[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [loading, setLoading] = useState(true);

  const [searchParams, setSearchParams] = useSearchParams();

  const filtroPessoa = searchParams.get("pessoaId") || "";
  const filtroTipo = searchParams.get("tipo") || "";
  const filtroCategoria = searchParams.get("categoriaId") || "";
  const filtroBusca = searchParams.get("busca") || "";
  const filtroDataInicio = searchParams.get("dataInicio") || "";
  const filtroDataFim = searchParams.get("dataFim") || "";

  useEffect(() => {
    api.get("/api/Pessoas/resumo").then((res) => setPessoas(res.data.pessoas));
    api.get("/api/Categorias").then((res) => setCategorias(res.data));
  }, []);

  useEffect(() => {
    const carregarDados = async () => {
      setLoading(true);

      const params = new URLSearchParams();
      if (filtroPessoa) params.append("pessoaId", filtroPessoa);
      if (filtroTipo) params.append("tipo", filtroTipo);
      if (filtroCategoria) params.append("categoriaId", filtroCategoria);
      if (filtroBusca) params.append("busca", filtroBusca);
      if (filtroDataInicio) params.append("dataInicio", filtroDataInicio);
      if (filtroDataFim) {
        // Ajusta para o final do dia para garantir que pegue todas as transações da data final
        const [ano, mes, dia] = filtroDataFim.split("-").map(Number);
        const dataFimAjustada = new Date(ano, mes - 1, dia, 23, 59, 59, 999);
        params.append("dataFim", dataFimAjustada.toISOString());
      }

      try {
        const response = await api.get(`/api/Transacoes?${params.toString()}`);
        setTransacoes(response.data);
      } catch (err) {
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    carregarDados();
  }, [
    filtroPessoa,
    filtroTipo,
    filtroCategoria,
    filtroBusca,
    filtroDataInicio,
    filtroDataFim,
  ]);

  const updateFilter = (key: string, value: string) => {
    const newParams = new URLSearchParams(searchParams);
    if (value) {
      newParams.set(key, value);
    } else {
      newParams.delete(key);
    }
    setSearchParams(newParams);
  };

  return (
    <Container>
      <Header>
        <Title>Histórico de Lançamentos</Title>
      </Header>

      <FiltersContainer>
        {/* Filtro Texto */}
        <FilterGroup>
          <label
            style={{ display: "flex", alignItems: "center", gap: "0.25rem" }}
          >
            <Search size={14} /> Buscar
          </label>
          <input
            placeholder="Ex: Mercado..."
            value={filtroBusca}
            onChange={(e) => updateFilter("busca", e.target.value)}
          />
        </FilterGroup>

        {/* Filtro Data Inicio */}
        <FilterGroup>
          <label
            style={{ display: "flex", alignItems: "center", gap: "0.25rem" }}
          >
            <Calendar size={14} /> Data Inicial
          </label>
          <input
            type="date"
            value={filtroDataInicio}
            onChange={(e) => updateFilter("dataInicio", e.target.value)}
          />
        </FilterGroup>

        {/* Filtro Data Fim */}
        <FilterGroup>
          <label
            style={{ display: "flex", alignItems: "center", gap: "0.25rem" }}
          >
            <Calendar size={14} /> Data Final
          </label>
          <input
            type="date"
            value={filtroDataFim}
            onChange={(e) => updateFilter("dataFim", e.target.value)}
          />
        </FilterGroup>

        {/* Filtro Pessoa */}
        <FilterGroup>
          <label
            style={{ display: "flex", alignItems: "center", gap: "0.25rem" }}
          >
            <Filter size={14} /> Pessoa
          </label>
          <select
            value={filtroPessoa}
            onChange={(e) => updateFilter("pessoaId", e.target.value)}
          >
            <option value="">Todas</option>
            {pessoas.map((p) => (
              <option key={p.id} value={p.id}>
                {p.nome}
              </option>
            ))}
          </select>
        </FilterGroup>

        {/* Filtro Tipo */}
        <FilterGroup>
          <label
            style={{ display: "flex", alignItems: "center", gap: "0.25rem" }}
          >
            <Filter size={14} /> Tipo
          </label>
          <select
            value={filtroTipo}
            onChange={(e) => updateFilter("tipo", e.target.value)}
          >
            <option value="">Todos</option>
            <option value={TipoTransacao.Receita}>Receitas</option>
            <option value={TipoTransacao.Despesa}>Despesas</option>
          </select>
        </FilterGroup>

        {/* Filtro Categoria */}
        <FilterGroup>
          <label
            style={{ display: "flex", alignItems: "center", gap: "0.25rem" }}
          >
            <Filter size={14} /> Categoria
          </label>
          <select
            value={filtroCategoria}
            onChange={(e) => updateFilter("categoriaId", e.target.value)}
          >
            <option value="">Todas</option>
            {categorias
              .filter((c) => {
                // Filtra categorias compatíveis com o tipo selecionado (Receita/Despesa)
                if (!filtroTipo) return true;
                const tipoSelecionado = parseInt(filtroTipo);

                return (
                  c.finalidade === tipoSelecionado ||
                  c.finalidade === TipoTransacao.Ambas
                );
              })
              .map((c) => (
                <option key={c.id} value={c.id}>
                  {c.descricao}
                </option>
              ))}
          </select>
        </FilterGroup>
      </FiltersContainer>

      {loading ? (
        <LoadingContainer>Carregando histórico...</LoadingContainer>
      ) : transacoes.length === 0 ? (
        <p>Nenhum registro encontrado com esses filtros.</p>
      ) : (
        <Table>
          <thead>
            <tr>
              <th>Data</th>
              <th>Descrição</th>
              <th>Categoria</th>
              <th>Pessoa</th>
              <th>Tipo</th>
              <th>Valor</th>
            </tr>
          </thead>
          <tbody>
            {transacoes.map((t) => (
              <tr key={t.id}>
                <td title={new Date(t.data).toLocaleString("pt-BR")}>
                  <div
                    style={{
                      display: "flex",
                      flexDirection: "column",
                      lineHeight: "1.2",
                    }}
                  >
                    {/* Data em cima */}
                    <span style={{ fontWeight: 500 }}>
                      {new Date(t.data).toLocaleDateString("pt-BR", {
                        day: "2-digit",
                        month: "2-digit",
                        year: "2-digit",
                      })}
                    </span>
                    <span style={{ fontSize: "0.75rem", color: "#94a3b8" }}>
                      {new Date(t.data).toLocaleTimeString("pt-BR", {
                        hour: "2-digit",
                        minute: "2-digit",
                      })}
                    </span>
                  </div>
                </td>
                <td>{t.descricao}</td>
                <td>{t.categoriaDescricao}</td>
                <td>{t.pessoaNome}</td>
                <td>
                  <Badge $type={t.tipo}>{t.tipo}</Badge>
                </td>
                <td>
                  <ValorText $type={t.tipo}>
                    {t.tipo === "Despesa" ? "- " : "+ "}
                    {formatCurrency(t.valor)}
                  </ValorText>
                </td>
              </tr>
            ))}
          </tbody>
        </Table>
      )}
    </Container>
  );
}
