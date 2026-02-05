import { useEffect, useState } from "react";
import styled from "styled-components";
import api from "../../services/api";
import { TipoTransacao, type Categoria } from "../../types";
import { toast } from "sonner";
import { Plus, Pencil, Trash2, Save, X } from "lucide-react";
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

  input,
  select {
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

const Badge = styled.span<{ $type: number }>`
  background: ${(props) => {
    if (props.$type === TipoTransacao.Receita) return "#dcfce7";
    if (props.$type === TipoTransacao.Despesa) return "#fee2e2";
    return "#e0f2fe";
  }};
  color: ${(props) => {
    if (props.$type === TipoTransacao.Receita) return "#166534";
    if (props.$type === TipoTransacao.Despesa) return "#991b1b";
    return "#075985";
  }};
  padding: 0.25rem 0.75rem;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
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

export function Categorias() {
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [descricao, setDescricao] = useState("");
  const [finalidade, setFinalidade] = useState<number>(TipoTransacao.Despesa);
  const [editId, setEditId] = useState<string | null>(null);
  const [versaoDados, setVersaoDados] = useState(0);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  useEffect(() => {
    api
      .get<Categoria[]>("/api/Categorias")
      .then((res) => setCategorias(res.data))
      .catch(console.error);
  }, [versaoDados]);

  const handleEdit = (categoria: Categoria) => {
    setDescricao(categoria.descricao);
    setFinalidade(categoria.finalidade);
    setEditId(categoria.id);
  };

  const handleCancel = () => {
    setDescricao("");
    setFinalidade(TipoTransacao.Despesa);
    setEditId(null);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!descricao) {
      toast.warning("Informe a descrição da categoria.");
      return;
    }

    try {
      if (editId) {
        await api.put(`/api/Categorias/${editId}`, {
          descricao,
          finalidade: Number(finalidade),
        });
        toast.success("Categoria atualizada com sucesso!");
      } else {
        await api.post("/api/Categorias", {
          descricao,
          finalidade: Number(finalidade),
        });
        toast.success("Categoria cadastrada com sucesso!");
      }

      handleCancel();
      setVersaoDados((prev) => prev + 1);
    } catch (error) {
      console.error(error);
      toast.error("Erro ao salvar categoria.");
    }
  };

  const handleDelete = (id: string) => {
    setDeleteId(id);
  };

  const confirmDelete = async () => {
    if (!deleteId) return;
    try {
      await api.delete(`/api/Categorias/${deleteId}`);
      setVersaoDados((prev) => prev + 1);
      toast.success("Categoria removida com sucesso.");
    } catch (error) {
      console.error(error);
      toast.error(
        "Não foi possível deletar. Verifique se há transações vinculadas a esta categoria.",
      );
    } finally {
      setDeleteId(null);
    }
  };

  const getFinalidadeLabel = (tipo: number) => {
    switch (tipo) {
      case TipoTransacao.Despesa:
        return "Despesa";
      case TipoTransacao.Receita:
        return "Receita";
      case TipoTransacao.Ambas:
        return "Ambas";
      default:
        return "Desconhecido";
    }
  };

  return (
    <Container>
      <h2>Gerenciar Categorias</h2>

      <Form onSubmit={handleSubmit}>
        <FormGroup>
          <label>Descrição</label>
          <input
            value={descricao}
            onChange={(e) => setDescricao(e.target.value)}
            placeholder="Ex: Alimentação, Salário..."
            maxLength={400}
          />
        </FormGroup>

        <FormGroup style={{ flex: "0 0 200px" }}>
          <label>Finalidade</label>
          <select
            value={finalidade}
            onChange={(e) => setFinalidade(Number(e.target.value))}
          >
            <option value={TipoTransacao.Despesa}>Despesa</option>
            <option value={TipoTransacao.Receita}>Receita</option>
            <option value={TipoTransacao.Ambas}>Ambas</option>
          </select>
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
            <th>Descrição</th>
            <th>Finalidade</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          {categorias.map((c) => (
            <tr key={c.id}>
              <td>{c.descricao}</td>
              <td>
                <Badge $type={c.finalidade}>
                  {getFinalidadeLabel(c.finalidade)}
                </Badge>
              </td>
              <td>
                <ActionButton $variant="edit" onClick={() => handleEdit(c)}>
                  <Pencil size={14} /> Editar
                </ActionButton>
                <ActionButton
                  $variant="delete"
                  onClick={() => handleDelete(c.id)}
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
        title="Remover Categoria"
        description="Tem certeza que deseja remover esta categoria? Esta ação não poderá ser desfeita."
      />
    </Container>
  );
}
