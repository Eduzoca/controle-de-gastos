import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import styled from "styled-components";
import api from "../../services/api";
import { TipoTransacao } from "../../types";
import type { Categoria, ResumoPessoa } from "../../types";
import { AxiosError } from "axios";
import { toast } from "sonner";
import { CheckCircle2 } from "lucide-react";

const Container = styled.div`
  margin-top: 2rem;
`;

const Form = styled.form`
  background: var(--surface);
  padding: 2.5rem;
  border-radius: 0.75rem;
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
  box-shadow:
    0 4px 6px -1px rgba(0, 0, 0, 0.1),
    0 2px 4px -1px rgba(0, 0, 0, 0.06);
  max-width: 600px;
  margin: 0 auto;
`;

const Title = styled.h2`
  margin-bottom: 1rem;
  text-align: center;
  color: var(--title);
`;

const FormGroup = styled.div`
  display: flex;
  flex-direction: column;
  gap: 0.5rem;

  label {
    font-size: 0.875rem;
    color: var(--secondary);
    font-weight: 500;
  }

  input,
  select {
    padding: 0.75rem;
    border: 1px solid var(--border);
    border-radius: 0.375rem;
    background: white;
    outline: none;
    font-size: 1rem;
    transition: all 0.2s;

    &:focus {
      border-color: var(--primary);
      box-shadow: 0 0 0 3px rgba(79, 70, 229, 0.1);
    }
  }
`;

const RadioGroup = styled.div`
  display: flex;
  gap: 2rem;
  margin-top: 0.5rem;

  label {
    display: flex;
    align-items: center;
    gap: 0.5rem;
    cursor: pointer;
    font-size: 1rem;
    color: var(--text);
  }

  input[type="radio"] {
    width: 1.2rem;
    height: 1.2rem;
    accent-color: var(--primary);
  }
`;

const Button = styled.button`
  background: var(--primary);
  color: white;
  padding: 1rem;
  border: 0;
  border-radius: 0.375rem;
  font-weight: 600;
  font-size: 1rem;
  margin-top: 1rem;
  transition: filter 0.2s;

  &:hover {
    background: var(--primary-hover);
  }
`;

/**
 * Formulário para cadastro de novas transações (Receitas ou Despesas).
 */
export function Transacoes() {
  const navigate = useNavigate();
  const [pessoas, setPessoas] = useState<ResumoPessoa[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);

  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState("");
  const [tipo, setTipo] = useState<number>(TipoTransacao.Despesa);
  const [pessoaId, setPessoaId] = useState("");
  const [categoriaId, setCategoriaId] = useState("");

  useEffect(() => {
    api
      .get("/api/Pessoas/resumo")
      .then((res) => setPessoas(res.data.pessoas))
      .catch(console.error);

    api
      .get("/api/Categorias")
      .then((res) => setCategorias(res.data))
      .catch(console.error);
  }, []);

  // REGRA DE NEGÓCIO: Restringir a utilização de categorias conforme o valor definido no campo finalidade.
  const categoriasFiltradas = categorias.filter(
    (c) => c.finalidade === tipo || c.finalidade === TipoTransacao.Ambas,
  );

  // REGRA DE NEGÓCIO (UX): Verifica se a pessoa selecionada é menor de idade.
  const pessoaSelecionada = pessoas.find((p) => p.id === pessoaId);
  const isMenorDeIdade = pessoaSelecionada
    ? pessoaSelecionada.idade < 18
    : false;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    const valorFloat = parseFloat(valor.replace(",", "."));

    if (
      !descricao ||
      !valor ||
      isNaN(valorFloat) ||
      valorFloat <= 0 ||
      !pessoaId ||
      !categoriaId
    ) {
      toast.warning("Preencha todos os campos corretamente!");
      return;
    }

    const payload = {
      descricao,
      valor: valorFloat,
      tipo,
      pessoaId,
      categoriaId,
    };

    try {
      await api.post("/api/Transacoes", payload);

      toast.success("Transação registrada com sucesso!", {
        action: {
          label: "Ver no Histórico",
          onClick: () =>
            navigate(
              `/historico?pessoaId=${pessoaId}&categoriaId=${categoriaId}&tipo=${tipo}`,
            ),
        },
      });

      setDescricao("");
      setValor("");
      setPessoaId("");
      setCategoriaId("");
    } catch (error) {
      console.error(error);

      const err = error as AxiosError<{
        error?: string;
        errors?: Record<string, string[]>;
      }>;

      const responseData = err.response?.data;
      const mensagemBackend = responseData?.error || "Erro desconhecido.";

      if (responseData?.errors) {
        // Trata erros de validação do FluentValidation (array de erros)
        const primeiroErro = Object.values(responseData.errors)[0];
        const textoErro = Array.isArray(primeiroErro)
          ? primeiroErro[0]
          : primeiroErro;

        toast.error(`Erro de Validação: ${textoErro}`);
      } else {
        toast.error(`Erro: ${mensagemBackend}`);
      }
    }
  };

  return (
    <Container>
      <Form onSubmit={handleSubmit}>
        <Title>Nova Transação</Title>

        <FormGroup>
          <label>Tipo de Transação</label>
          <RadioGroup>
            <label>
              <input
                type="radio"
                name="tipo"
                checked={tipo === TipoTransacao.Despesa}
                onChange={() => {
                  setTipo(TipoTransacao.Despesa);
                  setCategoriaId("");
                }}
              />
              Despesa (Saída)
            </label>
            <label>
              <input
                type="radio"
                name="tipo"
                checked={tipo === TipoTransacao.Receita}
                onChange={() => {
                  setTipo(TipoTransacao.Receita);
                  setCategoriaId("");
                }}
                disabled={isMenorDeIdade}
              />
              Receita (Entrada)
            </label>
            {isMenorDeIdade && (
              <small
                style={{
                  color: "var(--danger)",
                  fontSize: "0.75rem",
                  marginTop: "0.25rem",
                }}
              >
                Restrito para menores de 18 anos.
              </small>
            )}
          </RadioGroup>
        </FormGroup>

        <FormGroup>
          <label>Descrição</label>
          <input
            value={descricao}
            onChange={(e) => setDescricao(e.target.value)}
            placeholder="Ex: Pagamento do Aluguel"
            maxLength={400}
          />
        </FormGroup>

        <FormGroup>
          <label>Valor (R$)</label>
          <input
            type="number"
            step="0.01"
            min="0.01"
            value={valor}
            onChange={(e) => setValor(e.target.value)}
            placeholder="0,00"
          />
        </FormGroup>

        <FormGroup>
          <label>Pessoa</label>
          <select
            value={pessoaId}
            onChange={(e) => setPessoaId(e.target.value)}
          >
            <option value="">Selecione uma pessoa...</option>
            {pessoas.map((p) => (
              <option key={p.id} value={p.id}>
                {p.nome}
              </option>
            ))}
          </select>
        </FormGroup>

        <FormGroup>
          <label>Categoria</label>
          <select
            value={categoriaId}
            onChange={(e) => setCategoriaId(e.target.value)}
            disabled={!tipo && tipo !== 0}
          >
            <option value="">Selecione uma categoria...</option>
            {categoriasFiltradas.map((c) => (
              <option key={c.id} value={c.id}>
                {c.descricao}
              </option>
            ))}
          </select>
          {categoriasFiltradas.length === 0 && (
            <small style={{ color: "orange" }}>
              Nenhuma categoria cadastrada para este tipo (Receita/Despesa).
            </small>
          )}
        </FormGroup>

        <Button
          type="submit"
          style={{
            display: "flex",
            alignItems: "center",
            justifyContent: "center",
            gap: "0.5rem",
          }}
        >
          <CheckCircle2 size={20} />
          Confirmar Lançamento
        </Button>
      </Form>
    </Container>
  );
}
