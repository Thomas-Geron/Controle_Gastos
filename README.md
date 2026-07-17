# Controle de Gastos Residenciais

Sistema de controle de gastos residenciais com cadastro de pessoas, cadastro de transações e consulta de totais.

## Tecnologias

| Camada    | Stack                                             |
|-----------|---------------------------------------------------|
| Back-end  | .NET 8 / C# — ASP.NET Core Web API + EF Core      |
| Banco     | SQLite (arquivo local, persiste entre execuções)  |
| Front-end | React 18 + TypeScript + Vite                      |

## Como executar

Pré-requisitos: [SDK do .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0) e [Node.js 18+](https://nodejs.org/).

**1. Back-end** (terminal 1):

```bash
cd backend
dotnet run
```

A API sobe em `http://localhost:5000`. Na primeira execução, o banco `controle_gastos.db` é criado automaticamente. A documentação interativa (Swagger) fica em `http://localhost:5000/swagger`.

**2. Front-end** (terminal 2):

```bash
cd frontend
npm install
npm run dev
```

A aplicação abre em `http://localhost:5173`.

## Funcionalidades e regras de negócio

**Cadastro de pessoas** — criação, listagem e deleção. Cada pessoa possui identificador (único, gerado automaticamente pelo banco), nome e idade. Ao deletar uma pessoa, todas as suas transações são apagadas (DELETE CASCADE configurado no EF Core).

**Cadastro de transações** — criação e listagem. Cada transação possui identificador automático, descrição, valor, tipo (despesa/receita) e a pessoa associada. Regras validadas no back-end:

- A pessoa informada deve existir no cadastro (HTTP 404 caso contrário);
- Pessoas menores de 18 anos podem cadastrar apenas despesas (HTTP 400 caso contrário) — a interface também desabilita a opção "Receita" para menores, mas a validação de verdade é do servidor;
- O valor deve ser maior que zero — aceitar valores negativos permitiria burlar a regra do menor de idade (uma "despesa" negativa atuaria como receita).

**Consulta de totais** — lista todas as pessoas cadastradas (inclusive as sem transações) com total de receitas, total de despesas e saldo (receitas − despesas), e ao final exibe o total geral consolidado com o saldo líquido. Os cálculos são feitos no banco de dados via agregação SQL gerada pelo EF Core.

## Estrutura do projeto

```
backend/
├── Models/        # Entidades (Pessoa, Transacao) mapeadas pelo EF Core
├── Data/          # AppDbContext: configuração do banco e relacionamentos
├── DTOs/          # Objetos de entrada/saída da API, com validações
├── Controllers/   # Endpoints REST (Pessoas, Transacoes, Totais)
└── Program.cs     # Configuração da aplicação (EF, CORS, Swagger)

frontend/
└── src/
    ├── types.ts        # Interfaces TS espelhando os DTOs do back-end
    ├── api.ts          # Camada de acesso à API (fetch tipado + erros)
    ├── App.tsx         # Navegação por abas
    └── components/     # Telas: Pessoas, Transacoes, Totais
```

## Decisões técnicas

- **SQLite + EF Core**: atende ao requisito de persistência sem exigir instalação de servidor de banco — basta `dotnet run`.
- **`decimal` para valores monetários**: evita erros de arredondamento de ponto flutuante binário.
- **DTOs separados das entidades**: o cliente nunca envia o `Id` (gerado pelo banco), a serialização não entra em ciclo (Pessoa → Transações → Pessoa…) e as validações ficam na borda da API.
- **Enum para o tipo da transação**: impossibilita valores fora de "Despesa"/"Receita" já na desserialização.
- **`EnsureCreated` em vez de Migrations**: simplifica a execução para avaliação; em produção, Migrations seriam usadas para versionar o schema.
