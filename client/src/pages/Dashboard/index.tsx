import { useEffect, useState } from "react";
import styled from "styled-components";
import { useNavigate } from "react-router-dom";
import api from "../../services/api";
import { formatCurrency } from "../../utils/format";
import { AxiosError } from "axios";
import { toast } from "sonner";
import { TrendingUp, TrendingDown, DollarSign, PiggyBank } from "lucide-react";
import {
  type RelatorioGeralPessoas,
  type RelatorioGeralCategorias,
  type TransacaoDetalhe,
  type ResumoCategoria,
  type ResumoPessoa,
} from "../../types";
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
  PieChart,
  Pie,
  Cell,
  ReferenceLine,
} from "recharts";

const Container = styled.div``;
const Title = styled.h2`
  margin-bottom: 1rem;
  color: var(--title);
  font-size: 1.25rem;
`;

const TotalCard = styled.div`
  margin-top: 1.5rem;
  background: var(--surface);
  padding: 1.5rem;
  border-radius: 0.5rem;
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1.5rem;
  border: 1px solid var(--border);
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
`;

const ValueText = styled.span<{ $variant?: "green" | "red" }>`
  color: ${(props) =>
    props.$variant === "green"
      ? "var(--success)"
      : props.$variant === "red"
        ? "var(--danger)"
        : "var(--text)"};
  font-weight: 500;
`;

const Table = styled.table`
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  background: var(--surface);
  border-radius: 0.5rem;
  border: 1px solid var(--border);
  overflow: hidden;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);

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
  }

  tbody tr {
    cursor: pointer;
    transition: background 0.15s;

    &:last-child td {
      border-bottom: none;
    }

    &:hover {
      background: #f1f5f9;
    }
  }
`;

const Section = styled.div`
  margin-bottom: 3rem;
`;

const KpiGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
`;

const KpiCard = styled.div<{
  $type: "receita" | "despesa" | "saldo" | "economia";
}>`
  background: ${(props) => {
    switch (props.$type) {
      case "receita":
        return "linear-gradient(135deg, #10b981 0%, #059669 100%)";
      case "despesa":
        return "linear-gradient(135deg, #ef4444 0%, #dc2626 100%)";
      case "saldo":
        return "linear-gradient(135deg, #4f46e5 0%, #4338ca 100%)";
      case "economia":
        return "linear-gradient(135deg, #0ea5e9 0%, #0284c7 100%)";
      default:
        return "var(--surface)";
    }
  }};
  padding: 1.5rem;
  border-radius: 1rem;
  border: 0;
  box-shadow: ${(props) => {
    switch (props.$type) {
      case "receita":
        return "0 10px 15px -3px rgba(16, 185, 129, 0.2)";
      case "despesa":
        return "0 10px 15px -3px rgba(239, 68, 68, 0.2)";
      case "saldo":
        return "0 10px 15px -3px rgba(79, 70, 229, 0.2)";
      case "economia":
        return "0 10px 15px -3px rgba(14, 165, 233, 0.2)";
      default:
        return "none";
    }
  }};
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  transition: transform 0.2s;
  color: white;
  position: relative;
  overflow: hidden;

  &:hover {
    transform: translateY(-4px);
  }

  span {
    color: rgba(255, 255, 255, 0.9);
    font-size: 0.875rem;
    font-weight: 500;
  }

  strong {
    font-size: 2rem;
    color: white;
    font-weight: 700;
    letter-spacing: -0.03em;
  }

  svg {
    position: absolute;
    right: -10px;
    bottom: -10px;
    opacity: 0.2;
  }
`;

const ChartsGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
  gap: 1.5rem;
  margin-bottom: 3rem;

  @media (max-width: 768px) {
    grid-template-columns: 1fr;
  }
`;

const ChartCard = styled.div`
  background: var(--surface);
  padding: 1.5rem;
  border-radius: 0.75rem;
  border: 1px solid var(--border);
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
  min-height: 350px;
  display: flex;
  flex-direction: column;

  h3 {
    margin-bottom: 1.5rem;
    font-size: 1rem;
    color: var(--secondary);
  }
`;

const LoadingContainer = styled.div`
  display: flex;
  justify-content: center;
  align-items: center;
  height: 50vh;
  font-size: 1.25rem;
  color: var(--secondary);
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

const PIE_COLORS = [
  "#4f46e5",
  "#10b981",
  "#f59e0b",
  "#ef4444",
  "#8b5cf6",
  "#ec4899",
  "#6366f1",
];

/**
 * Dashboard principal da aplicação.
 * Exibe KPIs, gráficos de barras e pizza para análise financeira.
 */
export function Dashboard() {
  const [dataPessoas, setDataPessoas] = useState<RelatorioGeralPessoas | null>(
    null,
  );
  const [dataCategorias, setDataCategorias] =
    useState<RelatorioGeralCategorias | null>(null);
  const [recentTransactions, setRecentTransactions] = useState<
    TransacaoDetalhe[]
  >([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [resPessoas, resCategorias, resTransacoes] = await Promise.all([
          api.get("/api/Pessoas/resumo"),
          api.get("/api/Categorias/resumo"),
          api.get("/api/Transacoes"),
        ]);

        setDataPessoas(resPessoas.data);
        setDataCategorias(resCategorias.data);

        const sorted = (resTransacoes.data as TransacaoDetalhe[]).sort(
          (a, b) => new Date(b.data).getTime() - new Date(a.data).getTime(),
        );
        setRecentTransactions(sorted.slice(0, 5));
      } catch (err) {
        console.error("Erro ao buscar dados para o dashboard:", err);
        const axiosError = err as AxiosError;
        if (axiosError.code === "ERR_NETWORK") {
          toast.error(
            "Não foi possível conectar ao servidor. Verifique se a API está rodando.",
          );
        } else {
          toast.error("Erro ao carregar dados do dashboard.");
        }
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, []);

  const handleRowClick = (id: string, tipo: "pessoa" | "categoria") => {
    const path =
      tipo === "categoria"
        ? `/historico?categoriaId=${id}`
        : `/historico?pessoaId=${id}`;
    navigate(path);
  };

  const handleChartClick = (
    data: { id?: string; payload?: { id?: string } } | undefined,
    type: "pessoa" | "categoria",
  ) => {
    if (!data) return;
    const id = data.id || data.payload?.id;
    if (id) {
      handleRowClick(id, type);
    }
  };

  if (loading) return <LoadingContainer>Carregando dados...</LoadingContainer>;

  if (!dataPessoas || !dataCategorias)
    return <LoadingContainer>Dados indisponíveis.</LoadingContainer>;

  const savingsRate =
    dataPessoas.totalGeralReceitas > 0
      ? ((dataPessoas.totalGeralReceitas - dataPessoas.totalGeralDespesas) /
          dataPessoas.totalGeralReceitas) *
        100
      : 0;

  const pieDataDespesas = dataCategorias.categorias
    .filter((c: ResumoCategoria) => c.totalDespesas > 0)
    .sort(
      (a: ResumoCategoria, b: ResumoCategoria) =>
        b.totalDespesas - a.totalDespesas,
    )
    .slice(0, 6)
    .map((c: ResumoCategoria) => ({
      id: c.id,
      name: c.descricao,
      value: c.totalDespesas,
    }));

  const pieDataReceitas = dataCategorias.categorias
    .filter((c: ResumoCategoria) => c.totalReceitas > 0)
    .sort(
      (a: ResumoCategoria, b: ResumoCategoria) =>
        b.totalReceitas - a.totalReceitas,
    )
    .slice(0, 6)
    .map((c: ResumoCategoria) => ({
      id: c.id,
      name: c.descricao,
      value: c.totalReceitas,
    }));

  return (
    <Container>
      <KpiGrid>
        <KpiCard $type="receita">
          <span>Total Receitas</span>
          <strong style={{ color: "white" }}>
            {formatCurrency(dataPessoas.totalGeralReceitas)}
          </strong>
          <TrendingUp size={100} />
        </KpiCard>
        <KpiCard $type="despesa">
          <span>Total Despesas</span>
          <strong style={{ color: "white" }}>
            {formatCurrency(dataPessoas.totalGeralDespesas)}
          </strong>
          <TrendingDown size={100} />
        </KpiCard>
        <KpiCard $type="saldo">
          <span>Saldo Geral</span>
          <strong style={{ color: "white" }}>
            {formatCurrency(dataPessoas.saldoGeral)}
          </strong>
          <DollarSign size={100} />
        </KpiCard>
        <KpiCard $type="economia">
          <span>Taxa de Economia</span>
          <strong style={{ color: "white" }}>{savingsRate.toFixed(1)}%</strong>
          <PiggyBank size={100} />
        </KpiCard>
      </KpiGrid>

      <ChartsGrid>
        <ChartCard>
          <h3>Receitas vs Despesas (por Pessoa)</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart
              data={dataPessoas.pessoas}
              margin={{ top: 5, right: 30, left: 20, bottom: 5 }}
            >
              <CartesianGrid
                strokeDasharray="3 3"
                vertical={false}
                stroke="#e2e8f0"
              />
              <XAxis
                dataKey="nome"
                axisLine={false}
                tickLine={false}
                tick={{ fill: "#64748b" }}
                interval={0}
                angle={0}
                textAnchor="end"
                height={70}
                tickFormatter={(value: string) => {
                  const name = value.split(" ")[0];
                  return name.length > 10 ? `${name.substring(0, 10)}...` : name;
                }}
              />
              <YAxis
                axisLine={false}
                tickLine={false}
                tick={{ fill: "#64748b" }}
                tickFormatter={(value: number) => `R$ ${value}`}
              />
              <Tooltip
                cursor={{ fill: "#f1f5f9" }}
                contentStyle={{
                  borderRadius: "8px",
                  border: "none",
                  boxShadow: "0 4px 6px -1px rgba(0,0,0,0.1)",
                }}
              />
              <Legend />
              <Bar
                dataKey="totalReceitas"
                name="Receitas"
                fill="#10b981"
                radius={[4, 4, 0, 0]}
                onClick={(data) => handleChartClick(data, "pessoa")}
                cursor="pointer"
              />
              <Bar
                dataKey="totalDespesas"
                name="Despesas"
                fill="#ef4444"
                radius={[4, 4, 0, 0]}
                onClick={(data) => handleChartClick(data, "pessoa")}
                cursor="pointer"
              />
            </BarChart>
          </ResponsiveContainer>
        </ChartCard>

        <ChartCard>
          <h3>Despesas por Categoria (Top 6)</h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={pieDataDespesas}
                cx="50%"
                cy="50%"
                innerRadius={60}
                outerRadius={100}
                paddingAngle={5}
                dataKey="value"
                onClick={(data) => handleChartClick(data, "categoria")}
                cursor="pointer"
              >
                {pieDataDespesas.map((_entry, index) => (
                  <Cell
                    key={`cell-${index}`}
                    fill={PIE_COLORS[index % PIE_COLORS.length]}
                  />
                ))}
              </Pie>
              <Tooltip
                formatter={(value: number | undefined) =>
                  formatCurrency(value || 0)
                }
                contentStyle={{
                  borderRadius: "8px",
                  border: "none",
                  boxShadow: "0 4px 6px -1px rgba(0,0,0,0.1)",
                }}
              />
              <Legend layout="vertical" verticalAlign="middle" align="right" />
            </PieChart>
          </ResponsiveContainer>
        </ChartCard>

        <ChartCard>
          <h3>Receitas por Categoria (Top 6)</h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={pieDataReceitas}
                cx="50%"
                cy="50%"
                innerRadius={60}
                outerRadius={100}
                paddingAngle={5}
                dataKey="value"
                onClick={(data) => handleChartClick(data, "categoria")}
                cursor="pointer"
              >
                {pieDataReceitas.map((_entry, index) => (
                  <Cell
                    key={`cell-${index}`}
                    fill={PIE_COLORS[index % PIE_COLORS.length]}
                  />
                ))}
              </Pie>
              <Tooltip
                formatter={(value: number | undefined) =>
                  formatCurrency(value || 0)
                }
                contentStyle={{
                  borderRadius: "8px",
                  border: "none",
                  boxShadow: "0 4px 6px -1px rgba(0,0,0,0.1)",
                }}
              />
              <Legend layout="vertical" verticalAlign="middle" align="right" />
            </PieChart>
          </ResponsiveContainer>
        </ChartCard>

        <ChartCard>
          <h3>Saldo Líquido por Pessoa</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart
              data={dataPessoas.pessoas}
              margin={{ top: 5, right: 30, left: 20, bottom: 5 }}
            >
              <CartesianGrid
                strokeDasharray="3 3"
                vertical={false}
                stroke="#e2e8f0"
              />
              <XAxis
                dataKey="nome"
                axisLine={false}
                tickLine={false}
                tick={{ fill: "#64748b" }}
                interval={0}
                angle={0}
                textAnchor="end"
                height={70}
                tickFormatter={(value: string) => {
                  const name = value.split(" ")[0];
                  return name.length > 10 ? `${name.substring(0, 10)}...` : name;
                }}
              />
              <YAxis
                axisLine={false}
                tickLine={false}
                tick={{ fill: "#64748b" }}
                tickFormatter={(value: number) => `R$ ${value}`}
              />
              <Tooltip
                cursor={{ fill: "#f1f5f9" }}
                formatter={(value: number | undefined) =>
                  formatCurrency(value || 0)
                }
                contentStyle={{
                  borderRadius: "8px",
                  border: "none",
                  boxShadow: "0 4px 6px -1px rgba(0,0,0,0.1)",
                }}
              />
              <ReferenceLine y={0} stroke="#94a3b8" />
              <Legend />
              <Bar
                dataKey="saldo"
                name="Saldo"
                onClick={(data) => handleChartClick(data, "pessoa")}
                cursor="pointer"
              >
                {dataPessoas.pessoas.map(
                  (entry: ResumoPessoa, index: number) => (
                    <Cell
                      key={`cell-${index}`}
                      fill={entry.saldo >= 0 ? "#10b981" : "#ef4444"}
                    />
                  ),
                )}
              </Bar>
            </BarChart>
          </ResponsiveContainer>
        </ChartCard>
      </ChartsGrid>

      <Section>
        <Title>Últimas Transações</Title>
        <Table>
          <thead>
            <tr>
              <th>Data</th>
              <th>Descrição</th>
              <th>Categoria</th>
              <th>Valor</th>
            </tr>
          </thead>
          <tbody>
            {recentTransactions.map((t: TransacaoDetalhe) => (
              <tr key={t.id} onClick={() => navigate("/historico")}>
                <td>
                  {new Date(t.data).toLocaleDateString("pt-BR", {
                    day: "2-digit",
                    month: "2-digit",
                  })}
                </td>
                <td>{t.descricao}</td>
                <td>
                  <Badge $type={t.tipo}>{t.tipo}</Badge>{" "}
                  <span
                    style={{ fontSize: "0.85rem", color: "var(--secondary)" }}
                  >
                    {t.categoriaDescricao}
                  </span>
                </td>
                <td>
                  <ValueText $variant={t.tipo === "Receita" ? "green" : "red"}>
                    {t.tipo === "Despesa" ? "- " : "+ "}
                    {formatCurrency(t.valor)}
                  </ValueText>
                </td>
              </tr>
            ))}
            {recentTransactions.length === 0 && (
              <tr>
                <td
                  colSpan={4}
                  style={{ textAlign: "center", padding: "2rem" }}
                >
                  Nenhuma transação recente.
                </td>
              </tr>
            )}
          </tbody>
        </Table>
      </Section>

      <Section>
        <Title>Detalhamento por Pessoa</Title>
        <Table>
          <thead>
            <tr>
              <th>Nome</th>
              <th>Receitas</th>
              <th>Despesas</th>
              <th>Saldo</th>
            </tr>
          </thead>
          <tbody>
            {dataPessoas.pessoas.map((p: ResumoPessoa) => (
              <tr key={p.id} onClick={() => handleRowClick(p.id, "pessoa")}>
                <td>{p.nome}</td>
                <td>
                  <ValueText $variant="green">
                    {formatCurrency(p.totalReceitas)}
                  </ValueText>
                </td>
                <td>
                  <ValueText $variant="red">
                    {formatCurrency(p.totalDespesas)}
                  </ValueText>
                </td>
                <td>
                  <ValueText $variant={p.saldo >= 0 ? "green" : "red"}>
                    {formatCurrency(p.saldo)}
                  </ValueText>
                </td>
              </tr>
            ))}
          </tbody>
        </Table>
        <TotalCard>
          <div style={{ display: "flex", flexDirection: "column" }}>
            <span style={{ fontSize: "0.875rem", color: "var(--secondary)" }}>
              Receitas
            </span>{" "}
            <ValueText style={{ fontSize: "1.25rem" }} $variant="green">
              {formatCurrency(dataPessoas.totalGeralReceitas)}
            </ValueText>
          </div>
          <div style={{ display: "flex", flexDirection: "column" }}>
            <span style={{ fontSize: "0.875rem", color: "var(--secondary)" }}>
              Despesas
            </span>{" "}
            <ValueText style={{ fontSize: "1.25rem" }} $variant="red">
              {formatCurrency(dataPessoas.totalGeralDespesas)}
            </ValueText>
          </div>
          <div style={{ display: "flex", flexDirection: "column" }}>
            <span style={{ fontSize: "0.875rem", color: "var(--secondary)" }}>
              Saldo Geral
            </span>{" "}
            <ValueText
              style={{ fontSize: "1.25rem" }}
              $variant={dataPessoas.saldoGeral >= 0 ? "green" : "red"}
            >
              {formatCurrency(dataPessoas.saldoGeral)}
            </ValueText>
          </div>
        </TotalCard>
      </Section>

      <hr style={{ border: "0", borderTop: "1px solid #e2e8f0" }} />

      <Section>
        <Title>Resumo por Categoria</Title>
        <Table>
          <thead>
            <tr>
              <th>Categoria</th>
              <th>Receitas</th>
              <th>Despesas</th>
              <th>Saldo</th>
            </tr>
          </thead>
          <tbody>
            {dataCategorias.categorias.map((c: ResumoCategoria) => (
              <tr key={c.id} onClick={() => handleRowClick(c.id, "categoria")}>
                <td>{c.descricao}</td>
                <td>
                  <ValueText $variant="green">
                    {formatCurrency(c.totalReceitas)}
                  </ValueText>
                </td>
                <td>
                  <ValueText $variant="red">
                    {formatCurrency(c.totalDespesas)}
                  </ValueText>
                </td>
                <td>
                  <ValueText $variant={c.saldo >= 0 ? "green" : "red"}>
                    {formatCurrency(c.saldo)}
                  </ValueText>
                </td>
              </tr>
            ))}
          </tbody>
        </Table>
      </Section>
    </Container>
  );
}
