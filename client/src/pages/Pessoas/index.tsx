import { useEffect, useState } from "react";
import styled from "styled-components";
import api from "../../services/api";
import type { ResumoPessoa, RelatorioGeralPessoas } from "../../types";
import { toast } from "sonner";
import { Pencil, Trash2, Plus, Save, X } from "lucide-react";
import { ConfirmationModal } from "../../components/ConfirmationModal";

const Container = styled.div`
  margin-top: 2rem;
`;

const Form = styled.form`
  background: var(--surface);
  padding: 2rem;
  border-radius: 0.5rem;
  display: flex;
  gap: 1rem;
  align-items: flex-end;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  margin-bottom: 2rem;

  @media (max-width: 768px) {
    flex-direction: column;
    align-items: stretch;
  }
`;

const FormGroup = styled.div`
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  flex: 1;

  label {
    font-size: 0.875rem;
    color: var(--secondary);
  }

  input {
    padding: 0.75rem;
    border: 1px solid var(--border);
    border-radius: 0.375rem;
    outline: none;
    transition: all 0.2s;
    &:focus {
      border-color: var(--primary);
      box-shadow: 0 0 0 3px rgba(79, 70, 229, 0.1);
    }
  }
`;

const Button = styled.button<{ $variant?: "secondary" }>`
  background: ${(props) =>
    props.$variant === "secondary" ? "var(--secondary)" : "var(--primary)"};
  color: white;
  padding: 0.75rem 1.5rem;
  border: 0;
  border-radius: 0.375rem;
  font-weight: 600;
  transition: filter 0.2s;
  cursor: pointer;

  &:hover {
    filter: brightness(1.1);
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

const ActionButton = styled.button<{ $variant?: "edit" | "delete" }>`
  background: transparent;
  border: 1px solid
    ${(props) =>
      props.$variant === "edit" ? "var(--primary)" : "var(--danger)"};
  color: ${(props) =>
    props.$variant === "edit" ? "var(--primary)" : "var(--danger)"};
  padding: 0.5rem 1rem;
  border-radius: 0.375rem;
  font-size: 0.875rem;
  margin-left: 0.5rem;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  gap: 0.25rem;

  &:hover {
    background: ${(props) =>
      props.$variant === "edit" ? "var(--primary)" : "var(--danger)"};
    color: white;
  }
`;

/**
 * Página de gerenciamento de Pessoas (CRUD).
 * Permite listar, criar, editar e remover pessoas do sistema.
 */
export function Pessoas() {
  const [pessoas, setPessoas] = useState<ResumoPessoa[]>([]);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState("");
  const [editId, setEditId] = useState<string | null>(null);
  const [versaoDados, setVersaoDados] = useState(0);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  useEffect(() => {
    api
      .get<RelatorioGeralPessoas>("/api/Pessoas/resumo")
      .then((response) => setPessoas(response.data.pessoas))
      .catch(console.error);
  }, [versaoDados]);

  const handleEdit = (pessoa: ResumoPessoa) => {
    setNome(pessoa.nome);
    setIdade(String(pessoa.idade));
    setEditId(pessoa.id);
  };

  const handleCancel = () => {
    setNome("");
    setIdade("");
    setEditId(null);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    const idadeInt = parseInt(idade);
    if (!nome || !idade || isNaN(idadeInt)) {
      toast.warning("Por favor, preencha o nome e uma idade válida.");
      return;
    }

    try {
      if (editId) {
        await api.put(`/api/Pessoas/${editId}`, {
          nome,
          idade: idadeInt,
        });
        toast.success("Pessoa atualizada com sucesso!");
      } else {
        await api.post("/api/Pessoas", {
          nome,
          idade: idadeInt,
        });
        toast.success("Pessoa cadastrada com sucesso!");
      }

      handleCancel();
      setVersaoDados((prev) => prev + 1);
    } catch (error) {
      console.error(error);
      toast.error("Erro ao salvar dados.");
    }
  };

  const handleDelete = (id: string) => {
    setDeleteId(id);
  };

  const confirmDelete = async () => {
    if (!deleteId) return;
    try {
      await api.delete(`/api/Pessoas/${deleteId}`);
      setVersaoDados((prev) => prev + 1);
      toast.success("Pessoa removida com sucesso.");
    } catch (error) {
      console.error(error);
      toast.error("Erro ao deletar pessoa.");
    } finally {
      setDeleteId(null);
    }
  };

  return (
    <Container>
      <h2>Gerenciar Pessoas</h2>

      <Form onSubmit={handleSubmit}>
        <FormGroup>
          <label>Nome</label>
          <input
            value={nome}
            onChange={(e) => setNome(e.target.value)}
            placeholder="Ex: João Silva"
            maxLength={200}
          />
        </FormGroup>

        <FormGroup style={{ flex: "0 0 100px" }}>
          <label>Idade</label>
          <input
            type="number"
            value={idade}
            onChange={(e) => setIdade(e.target.value)}
            placeholder="00"
          />
        </FormGroup>

        <div style={{ display: "flex", gap: "0.5rem" }}>
          <Button
            type="submit"
            style={{ display: "flex", alignItems: "center", gap: "0.5rem" }}
          >
            {editId ? <Save size={18} /> : <Plus size={18} />}
            {editId ? "Salvar" : "Cadastrar"}
          </Button>

          {editId && (
            <Button
              type="button"
              $variant="secondary"
              onClick={handleCancel}
              style={{ display: "flex", alignItems: "center", gap: "0.5rem" }}
            >
              <X size={18} />
              Cancelar
            </Button>
          )}
        </div>
      </Form>

      <Table>
        <thead>
          <tr>
            <th>Nome</th>
            <th>Idade</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          {pessoas.map((p) => (
            <tr key={p.id}>
              <td>{p.nome}</td>
              <td>{p.idade} anos</td>
              <td>
                <ActionButton $variant="edit" onClick={() => handleEdit(p)}>
                  <Pencil size={14} /> Editar
                </ActionButton>
                <ActionButton
                  $variant="delete"
                  onClick={() => handleDelete(p.id)}
                >
                  <Trash2 size={14} /> Remover
                </ActionButton>
              </td>
            </tr>
          ))}
        </tbody>
      </Table>

      <ConfirmationModal
        isOpen={!!deleteId}
        onClose={() => setDeleteId(null)}
        onConfirm={confirmDelete}
        title="Remover Pessoa"
        description="Tem certeza que deseja remover esta pessoa? Todas as transações vinculadas a ela também serão excluídas permanentemente."
      />
    </Container>
  );
}
