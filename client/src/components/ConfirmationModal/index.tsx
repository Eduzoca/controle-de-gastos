import styled from "styled-components";
import { X, AlertTriangle } from "lucide-react";

const Overlay = styled.div`
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.6);
  backdrop-filter: blur(4px);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 9999;
  animation: fadeIn 0.2s ease-out;

  @keyframes fadeIn {
    from { opacity: 0; }
    to { opacity: 1; }
  }
`;

const ModalContainer = styled.div`
  background: var(--surface);
  padding: 2rem;
  border-radius: 1rem;
  width: 90%;
  max-width: 420px;
  box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25);
  position: relative;
  animation: slideUp 0.3s cubic-bezier(0.16, 1, 0.3, 1);

  @keyframes slideUp {
    from { transform: translateY(20px); opacity: 0; }
    to { transform: translateY(0); opacity: 1; }
  }
`;

const Header = styled.div`
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1rem;
`;

const IconContainer = styled.div`
  background: #fee2e2;
  padding: 0.75rem;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--danger);
`;

const Title = styled.h3`
  font-size: 1.25rem;
  font-weight: 600;
  color: var(--title);
`;

const Description = styled.p`
  color: var(--secondary);
  margin-bottom: 2rem;
  line-height: 1.6;
`;

const Actions = styled.div`
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
`;

const Button = styled.button<{ $variant?: "primary" | "secondary" }>`
  padding: 0.75rem 1.5rem;
  border-radius: 0.5rem;
  font-weight: 600;
  border: none;
  cursor: pointer;
  transition: all 0.2s;

  ${props => props.$variant === "primary" ? `
    background: var(--danger);
    color: white;
    &:hover { filter: brightness(1.1); }
  ` : `
    background: transparent;
    border: 1px solid var(--border);
    color: var(--text);
    &:hover { background: var(--background); }
  `}
`;

const CloseButton = styled.button`
  position: absolute;
  top: 1rem;
  right: 1rem;
  background: transparent;
  border: none;
  color: var(--secondary);
  cursor: pointer;
  &:hover { color: var(--text); }
`;

interface ConfirmationModalProps {
  isOpen: boolean;
  onClose: () => void;
  onConfirm: () => void;
  title: string;
  description: string;
}

export function ConfirmationModal({ isOpen, onClose, onConfirm, title, description }: ConfirmationModalProps) {
  if (!isOpen) return null;

  return (
    <Overlay onClick={onClose}>
      <ModalContainer onClick={e => e.stopPropagation()}>
        <CloseButton onClick={onClose}><X size={20} /></CloseButton>
        
        <Header>
          <IconContainer>
            <AlertTriangle size={24} />
          </IconContainer>
          <Title>{title}</Title>
        </Header>

        <Description>{description}</Description>

        <Actions>
          <Button $variant="secondary" onClick={onClose}>Cancelar</Button>
          <Button $variant="primary" onClick={() => { onConfirm(); onClose(); }}>Sim, remover</Button>
        </Actions>
      </ModalContainer>
    </Overlay>
  );
}
