# Controle de Gastos Residenciais

![Status](https://img.shields.io/badge/Status-Concluído-success?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

Sistema fullstack para gerenciamento de despesas e receitas familiares. Desenvolvido como teste técnico para vaga de desenvolvedor C# .NET Full Stack.

## Tecnologias

![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![React](https://img.shields.io/badge/React-20232A?style=for-the-badge&logo=react&logoColor=61DAFB)
![TypeScript](https://img.shields.io/badge/TypeScript-007ACC?style=for-the-badge&logo=typescript&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-07405E?style=for-the-badge&logo=sqlite&logoColor=white)
![Vite](https://img.shields.io/badge/Vite-B73BFE?style=for-the-badge&logo=vite&logoColor=FFD62E)

## Índice

- [Tecnologias](#tecnologias)
- [Pré-requisitos](#pré-requisitos)
- [Como Rodar o Projeto](#como-rodar-o-projeto)
- [Funcionalidades e Regras de Negócio](#funcionalidades-e-regras-de-negócio)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Licença](#licença)

## Pré-requisitos

Certifique-se de ter instalado em sua máquina:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (versão 18 ou superior recomendada)
- [Git](https://git-scm.com/)

## Como Rodar o Projeto

Siga as instruções abaixo para executar a aplicação em ambiente de desenvolvimento.

### Backend (API)

1.  Abra um terminal na raiz do projeto (`/ControleDeGastos`).
2.  Restaure as dependências e compile o projeto:
    ```bash
    dotnet build
    ```
3.  Inicialize o banco de dados com dados de teste (Seed):
    ```bash
    dotnet run --project src/ControleDeGastos.API --seed
    ```
    > Isso criará o arquivo `app.db` na raiz da API e populará com categorias e pessoas iniciais.
4.  Inicie a API:
    ```bash
    dotnet run --project src/ControleDeGastos.API
    ```

    - API: `https://localhost:7227`
    - Swagger: `https://localhost:7227/swagger`

### Frontend

1.  Abra um **novo terminal**.
2.  Navegue até a pasta do cliente:
    ```bash
    cd client
    ```
3.  Instale as dependências:
    ```bash
    npm install
    ```
4.  Inicie o servidor de desenvolvimento:
    ```bash
    npm run dev
    ```
5.  Acesse a aplicação: `http://localhost:5173`

## Funcionalidades e Regras de Negócio

### Funcionalidades

- **Dashboard**: Visão geral com gráficos de receitas vs despesas, saldo por pessoa e categorias mais movimentadas.
- **Transações**: Cadastro de receitas e despesas.
- **Pessoas**: Gerenciamento de membros da família (CRUD). Ao excluir uma pessoa, todas as suas transações são removidas (Cascade Delete).
- **Categorias**: Gerenciamento de categorias financeiras.
- **Histórico**: Listagem de transações com filtros por pessoa, categoria, tipo e data.

### Regras de Negócio

- **Menores de Idade**: Pessoas com menos de 18 anos não podem registrar receitas, apenas despesas.
- **Categorias**:
  - Transações de **Despesa** só aceitam categorias do tipo _Despesa_ ou _Ambas_.
  - Transações de **Receita** só aceitam categorias do tipo _Receita_ ou _Ambas_.
- **Valores**: O valor da transação deve ser sempre positivo.

## Estrutura do Projeto

O projeto segue uma arquitetura em camadas simplificada (Clean Architecture):

| Camada                                  | Descrição                                            |
| --------------------------------------- | ---------------------------------------------------- |
| **src/ControleDeGastos.Domain**         | Entidades, Enums e Interfaces (Núcleo do domínio).   |
| **src/ControleDeGastos.Application**    | Serviços, DTOs e Validações (Regras de aplicação).   |
| **src/ControleDeGastos.Infrastructure** | Implementação do EF Core, Repositórios e Migrations. |
| **src/ControleDeGastos.API**            | Controllers e configuração da Web API.               |
| **client**                              | Aplicação Frontend React.                            |

## Licença

Este projeto está licenciado sob a licença MIT.

---

<div align="center">
  <sub>Desenvolvido para fins de teste técnico.</sub>
</div>
