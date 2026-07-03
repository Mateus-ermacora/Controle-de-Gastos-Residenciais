# Sistema de Controle de Gastos Residenciais

Este projeto implementa um sistema completo de controle de gastos residenciais usando:

- Backend: .NET 8 (C#) com API REST e persistência em arquivos JSON
- Frontend: React com TypeScript e Vite

Funcionalidades:

- Cadastro de pessoas (criação, listagem, remoção)
- Cadastro de transações (criação e listagem)
- Consulta de totais (receitas, despesas e saldo)
- Exclusão de pessoa remove transações relacionadas
- Menores de 18 anos só podem cadastrar despesas

## Estrutura

- `backend/`: API .NET
- `frontend/`: aplicação React + TypeScript

## Como rodar

1. Instale o .NET 8 SDK para executar o backend
2. Execute o backend com `dotnet run` dentro da pasta `backend`
3. Instale dependências do frontend com `npm install` dentro da pasta `frontend`
4. Execute o frontend com `npm run dev`
5. Execute O + enter para abrir no browser

> O backend expõe a API em `http://localhost:5000`.