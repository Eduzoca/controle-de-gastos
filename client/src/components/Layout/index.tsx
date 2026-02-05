import { useState } from "react";
import styled from "styled-components";
import { NavLink, Outlet } from "react-router-dom";
import { 
  LayoutDashboard, 
  ArrowLeftRight, 
  History, 
  Users, 
  Tags, 
  Menu, 
  X, 
  Wallet 
} from "lucide-react";

// --- Styled Components ---

/**
 * Contêiner principal que envolve toda a tela, utilizando flexbox.
 * Garante que a aplicação ocupe 100% da altura e largura da viewport.
 */
const Screen = styled.div`
  display: flex;
  height: 100vh;
  width: 100vw;
  overflow: hidden; /* Impede scroll duplo, o scroll é gerenciado pelo MainContent */
`;

/**
 * A barra lateral de navegação.
 * É responsiva: fixa no desktop e se torna um menu "gaveta" em dispositivos móveis.
 * A prop `$isOpen` controla sua visibilidade no mobile.
 */
const Sidebar = styled.aside<{ $isOpen: boolean }>`
  width: var(--sidebar-width);
  background: var(--surface);
  border-right: 1px solid var(--border);
  display: flex;
  flex-direction: column;
  padding: 2rem 1.5rem;
  transition: transform 0.3s ease-in-out;
  z-index: 50;

  @media (max-width: 768px) {
    position: fixed;
    height: 100%;
    transform: translateX(${(props) => (props.$isOpen ? "0" : "-100%")});
    box-shadow: 4px 0 24px rgba(0, 0, 0, 0.1);
  }
`;

/**
 * Área do logotipo na parte superior da barra lateral.
 */
const LogoArea = styled.div`
  margin-bottom: 3rem;
  display: flex;
  align-items: center;
  justify-content: space-between;

  h1 {
    font-size: 1.5rem;
    color: var(--primary);
    font-weight: 700;
    display: flex;
    align-items: center;
    gap: 0.5rem;
  }
`;

/**
 * Lista de links de navegação.
 * Utiliza NavLink para estilização de links ativos.
 */
const NavList = styled.nav`
  display: flex;
  flex-direction: column;
  gap: 0.5rem;

  a {
    text-decoration: none;
    color: var(--secondary);
    font-size: 0.875rem;
    font-weight: 500;
    padding: 0.75rem 1rem;
    border-radius: 0.75rem;
    transition: all 0.2s;
    display: flex;
    align-items: center;
    gap: 0.75rem;

    &:hover {
      color: var(--primary);
      background: rgba(79, 70, 229, 0.04);
      transform: translateX(4px);
    }

    /* Classe 'active' é adicionada automaticamente pelo NavLink */
    &.active {
      color: var(--primary);
      background: rgba(79, 70, 229, 0.1);
      font-weight: 600;
    }
  }
`;

/**
 * Contêiner para o conteúdo principal da página.
 * É flexível e possui seu próprio scroll.
 */
const MainContent = styled.main`
  flex: 1;
  overflow-y: auto;
  padding: 2rem 3rem;
  position: relative;

  @media (max-width: 768px) {
    padding: 1.5rem;
    padding-top: 5rem; /* Deixa espaço para o MobileHeader fixo */
  }
`;

/**
 * Cabeçalho exibido apenas em telas pequenas, contendo o botão de menu.
 */
const MobileHeader = styled.header`
  display: none;
  @media (max-width: 768px) {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 0 1.5rem;
    height: 4rem;
    background: rgba(255, 255, 255, 0.9);
    backdrop-filter: blur(8px);
    border-bottom: 1px solid var(--border);
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    z-index: 40;
  }
`;

/**
 * Botão genérico usado para abrir e fechar a sidebar no mobile.
 */
const MenuButton = styled.button`
  background: transparent;
  border: none;
  font-size: 1.5rem;
  color: var(--text);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 55; /* Para ficar acima da sidebar */
`;

/**
 * Camada de sobreposição escura que é exibida atrás da sidebar
 * quando ela está aberta no mobile. Clicar nela fecha a sidebar.
 */
const Overlay = styled.div<{ $isOpen: boolean }>`
  display: none;
  @media (max-width: 768px) {
    display: ${(props) => (props.$isOpen ? "block" : "none")};
    position: fixed;
    inset: 0;
    background: rgba(0, 0, 0, 0.3);
    z-index: 45;
    backdrop-filter: blur(2px);
  }
`;

/**
 * Componente Layout principal da aplicação.
 * 
 * Fornece uma estrutura consistente com uma barra de navegação lateral (sidebar)
 * e uma área de conteúdo principal onde as páginas são renderizadas através do `Outlet`.
 * É totalmente responsivo, adaptando-se para dispositivos móveis com um menu "gaveta".
 */
export function Layout() {
  // Estado que controla se a sidebar está aberta ou fechada em dispositivos móveis.
  const [isSidebarOpen, setSidebarOpen] = useState(false);

  // Handler para fechar a sidebar, útil para os links de navegação.
  const closeSidebar = () => {
    if (window.innerWidth <= 768) {
      setSidebarOpen(false);
    }
  };
  return (
    <Screen>
      <Overlay $isOpen={isSidebarOpen} onClick={() => setSidebarOpen(false)} />

      <MobileHeader>
        <h1 style={{ fontSize: "1.25rem", color: "var(--primary)" }}>
          Finanças
        </h1>
        <MenuButton onClick={() => setSidebarOpen(true)}><Menu /></MenuButton>
      </MobileHeader>

      <Sidebar $isOpen={isSidebarOpen}>
        <LogoArea>
          <h1>
            <Wallet size={28} /> Finanças
          </h1>
          <MenuButton
            onClick={() => setSidebarOpen(false)}
            style={{ display: window.innerWidth > 768 ? "none" : "block" }}
          >
            <X />
          </MenuButton>
        </LogoArea>

        <NavList>
          <NavLink to="/" end onClick={closeSidebar}>
            <LayoutDashboard size={20} /> Dashboard
          </NavLink>
          <NavLink to="/transacoes" onClick={closeSidebar}>
            <ArrowLeftRight size={20} /> Nova Transação
          </NavLink>
          <NavLink to="/historico" onClick={closeSidebar}>
            <History size={20} /> Histórico
          </NavLink>
          <div
            style={{
              height: "1px",
              background: "var(--border)",
              margin: "1rem 0",
            }}
          />
          <NavLink to="/pessoas" onClick={closeSidebar}>
            <Users size={20} /> Pessoas
          </NavLink>
          <NavLink to="/categorias" onClick={closeSidebar}>
            <Tags size={20} /> Categorias
          </NavLink>
        </NavList>
      </Sidebar>

      <MainContent>
        <div
          style={{
            maxWidth: "1200px",
            margin: "0 auto",
            animation: "fadeInUp 0.5s ease-out",
          }}
        >
          {/* O Outlet renderiza o componente da rota filha correspondente */}
          <Outlet />
        </div>
      </MainContent>
    </Screen>
  );
}
