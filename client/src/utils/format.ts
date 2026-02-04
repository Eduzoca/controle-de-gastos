/**
 * Formata um valor numérico como uma string de moeda no padrão brasileiro (BRL).
 * 
 * @param value O valor numérico a ser formatado.
 * @returns Uma string formatada, por exemplo, R$ 1.234,56.
 */
export const formatCurrency = (value: number) => {
  return new Intl.NumberFormat('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  }).format(value);
};