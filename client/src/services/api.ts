import axios from "axios";

/**
 * Instância do Axios pré-configurada para fazer requisições à API backend.
 * A URL base é definida via variável de ambiente (VITE_API_BASE_URL).
 * @see /client/.env.development
 */
const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  timeout: 10000, // 10 segundos
});

export default api;
