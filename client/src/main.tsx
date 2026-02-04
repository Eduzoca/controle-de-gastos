/**
 * Ponto de entrada principal da aplicação React.
 * 
 * Este arquivo é responsável por renderizar o componente raiz (`App`)
 * na árvore DOM, dentro do elemento com o ID 'root'.
 * O `StrictMode` é utilizado para destacar potenciais problemas na aplicação.
 */
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import App from './App.tsx';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);