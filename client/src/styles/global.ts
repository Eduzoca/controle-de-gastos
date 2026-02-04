import { createGlobalStyle } from "styled-components";

/**
 * Componente de Estilo Global para a aplicação.
 * 
 * Injeta estilos globais, resets de CSS, variáveis de tema e outras
 * configurações de base que se aplicam a toda a aplicação.
 * Utiliza o `createGlobalStyle` do `styled-components`.
 */
export const GlobalStyle = createGlobalStyle`
  /**
   * Paleta de cores e variáveis de layout para o tema da aplicação.
   * Utilizar variáveis CSS permite consistência e facilita a manutenção do tema.
   */
  :root {
    --primary: #4f46e5;       /* Cor principal para botões e links */
    --primary-hover: #4338ca; /* Variação da cor principal para hover */
    --secondary: #64748b;     /* Cor secundária para textos e elementos menos importantes */
    --success: #10b981;       /* Cor para indicar sucesso (verde) */
    --danger: #ef4444;        /* Cor para indicar perigo ou erro (vermelho) */
    --background: #f8fafc;    /* Cor de fundo principal da página */
    --surface: #ffffff;       /* Cor de fundo para superfícies como cards e modais */
    --text: #334155;          /* Cor de texto padrão */
    --title: #0f172a;         /* Cor para títulos */
    --border: #e2e8f0;        /* Cor para bordas */
    --sidebar-width: 280px;   /* Largura da barra lateral */
  }

  /* Animação de entrada suave para elementos. */
  @keyframes fadeInUp {
    from {
      opacity: 0;
      transform: translateY(20px);
    }
    to {
      opacity: 1;
      transform: translateY(0);
    }
  }

  /* Reset de CSS básico */
  * {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
  }

  body {
    background-color: #f1f5f9;
    background-image: linear-gradient(to bottom right, #f1f5f9, #e2e8f0);
    min-height: 100vh;
    color: var(--text);
    -webkit-font-smoothing: antialiased; /* Melhora a renderização de fontes */
    overflow-y: scroll;
  }

  /* Estilização customizada da barra de rolagem */
  ::-webkit-scrollbar {
    width: 8px;
    height: 8px;
  }
  ::-webkit-scrollbar-track {
    background: var(--background);
  }
  ::-webkit-scrollbar-thumb {
    background: #cbd5e1;
    border-radius: 4px;
  }
  ::-webkit-scrollbar-thumb:hover {
    background: #94a3b8;
  }

  body, input, textarea, button {
    font-family: 'Inter', sans-serif;
    font-weight: 400;
    font-size: 0.9375rem; /* 15px */
    line-height: 1.5;
  }

  button {
    cursor: pointer;
  }
  
  h1, h2, h3, h4, h5, h6 {
    font-weight: 600;
    color: var(--title);
  }

  /* Estilo da seleção de texto */
  ::selection {
    background: var(--primary);
    color: white;
  }
`;
