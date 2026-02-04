import { BrowserRouter, Routes, Route } from "react-router-dom";
import { GlobalStyle } from "./styles/global";
import { Layout } from "./components/Layout";
import { Dashboard } from "./pages/Dashboard";
import { Pessoas } from "./pages/Pessoas";
import { Categorias } from "./pages/Categorias";
import { Transacoes } from "./pages/Transacoes";
import { Historico } from "./pages/Historico";
import { Toaster } from "sonner";

/**
 * Componente principal da aplicação que configura o roteamento.
 *
 * Utiliza o `BrowserRouter` para habilitar a navegação baseada em URL
 * e define todas as rotas da aplicação, aninhando as páginas
 * dentro de um `Layout` comum.
*/
function App() {
  return (
    <BrowserRouter>
      <Toaster richColors position="top-right" expand={true} />
      <GlobalStyle />
      <Routes>
        <Route path="/" element={<Layout />}>
          <Route index element={<Dashboard />} />
          <Route path="historico" element={<Historico />} />
          <Route path="pessoas" element={<Pessoas />} />
          <Route path="categorias" element={<Categorias />} />
          <Route path="transacoes" element={<Transacoes />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
