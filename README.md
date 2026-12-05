# OrderGenerator & OrderAccumulator

> Desafio técnico para a **Flowa** — aplicação full stack para envio de ordens e controle de exposição financeira por ativo.

![.NET](https://img.shields.io/badge/.NET-10.0-092C3B?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-ASP.NET_Core-092C3B?style=flat-square&logo=csharp&logoColor=white)
![React](https://img.shields.io/badge/React-19-092C3B?style=flat-square&logo=react&logoColor=61DAFB)
![TypeScript](https://img.shields.io/badge/TypeScript-5-092C3B?style=flat-square&logo=typescript&logoColor=3178C6)
![Vite](https://img.shields.io/badge/Vite-6-092C3B?style=flat-square&logo=vite&logoColor=646CFF)
![xUnit](https://img.shields.io/badge/Testes-xUnit-06A96D?style=flat-square)

Solução composta por duas aplicações independentes: um **backend** em ASP.NET Core responsável pelas regras de negócio e um **frontend** em React + TypeScript responsável pela interface de envio e acompanhamento das ordens.

## 🌐 Demonstração online

  <a href="https://flowa-order-challenge.pages.dev/">
    <img src="https://img.shields.io/badge/Acessar_Frontend-06A96D?style=for-the-badge&logo=cloudflarepages&logoColor=white" alt="Acessar Frontend" />
  </a>
  <a href="https://flowa-order-challenge.onrender.com/swagger">
    <img src="https://img.shields.io/badge/Documentação_API-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" alt="Documentação API" />
  </a>

## Índice

- [Demonstração online](#demonstração-online)
- [Visão geral](#visão-geral)
- [Arquitetura](#arquitetura)
- [Tecnologias utilizadas](#tecnologias-utilizadas)
- [Regras de negócio](#regras-de-negócio)
- [Pré-requisitos](#pré-requisitos)
- [Como executar localmente](#como-executar-localmente)
- [Contrato da API](#contrato-da-api)
- [Testes automatizados](#testes-automatizados)
- [Decisões técnicas](#decisões-técnicas)
- [Limitações e possíveis evoluções](#limitações-e-possíveis-evoluções)

---

## Visão geral

O projeto implementa o fluxo de registro de ordens de compra e venda para ativos financeiros, com controle de exposição por ativo.

- **OrderAccumulator (backend):** recebe ordens via API REST, valida os dados, calcula a exposição financeira projetada, aplica o limite por ativo e mantém o estado em memória.
- **OrderGenerator (frontend):** oferece a interface para envio das ordens, exibe o retorno da API (aceita/rejeitada/erro) e apresenta a exposição atual por ativo.

**Comunicação:** o frontend consome a API HTTP/JSON do backend. Ao carregar a tela, consulta as exposições atuais (`GET /api/orders/exposures`); ao enviar uma ordem, chama `POST /api/orders` e atualiza a interface com a resposta real da API.

## Arquitetura

### Separação de responsabilidades

| Aplicação            | Responsabilidade                                                                              | Fonte de verdade |
| -------------------- | --------------------------------------------------------------------------------------------- | ---------------- |
| **OrderGenerator**   | Interface, validação básica de UX, chamada HTTP, exibição de resultado/exposição              | Não              |
| **OrderAccumulator** | Validação definitiva, cálculo de exposição, limite por ativo, concorrência, estado em memória | Sim              |

### Diagrama de arquitetura

```mermaid
flowchart LR
    U[Usuário] --> FE[OrderGenerator<br/>React + TypeScript]
    FE -->|POST /api/orders<br/>GET /api/orders/exposures| BE[OrderAccumulator<br/>ASP.NET Core Web API]
    BE --> SVC[OrderAccumulatorService<br/>Singleton + lock]
    SVC --> MEM[(Exposições em memória<br/>PETR4 / VALE3 / VIIA4)]
```

### Fluxo de processamento de uma ordem

```mermaid
flowchart TD
    A[Recebe POST /api/orders] --> B[Validação da requisição<br/>OrderValidator]
    B -->|Inválida| C[HTTP 400<br/>sucesso=false, msg_erro]
    B -->|Válida| D[lock - seção crítica]
    D --> E[Calcula valor financeiro<br/>quantidade x preço]
    E --> F[Calcula exposição projetada<br/>Compra: +valor / Venda: -valor]
    F --> G{"Valor absoluto da exposição projetada <= 1.000.000?"}
    G -->|Não| H[HTTP 200<br/>sucesso=false, exposição atual mantida]
    G -->|Sim| I[Atualiza exposição do ativo]
    I --> J[HTTP 200<br/>sucesso=true, nova exposição]
```

### Estrutura de diretórios

```text
flowa-order-challenge/
├── README.md
├── OrderAccumulator/
│   ├── OrderAccumulator.sln
│   ├── OrderAccumulator.API/
│   │   ├── Controllers/          # OrdersController (POST /api/orders, GET /api/orders/exposures)
│   │   ├── Services/             # IOrderAccumulatorService / OrderAccumulatorService
│   │   ├── Models/               # DTOs e modelos internos
│   │   ├── Validators/           # OrderValidator
│   │   ├── Program.cs            # DI, CORS, Swagger/OpenAPI, tratamento de erro
│   │   └── appsettings.json      # CORS AllowedOrigins
│   └── OrderAccumulator.Tests/
│       └── Services/             # OrderAccumulatorServiceTests (xUnit)
└── OrderGenerator/
    ├── package.json
    ├── vite.config.ts
    └── src/
        ├── components/           # OrderForm, OrderResult, ExposureCard
        ├── services/             # orderService (Fetch API)
        ├── types/                # Tipos do contrato
        ├── styles.css
        └── App.tsx
```

## Tecnologias utilizadas

### Frontend

| Tecnologia   | Uso no projeto                  |
| ------------ | ------------------------------- |
| React 19     | Construção da interface         |
| TypeScript   | Tipagem estática                |
| Vite 6       | Dev server e build              |
| CSS          | Estilização (sem framework CSS) |
| Fetch API    | Comunicação HTTP com o backend  |
| Lucide React | Ícones da interface             |

### Backend

| Tecnologia           | Uso no projeto                  |
| -------------------- | ------------------------------- |
| .NET 10 / C#         | Plataforma e linguagem          |
| ASP.NET Core Web API | API REST                        |
| Swagger / OpenAPI    | Documentação e inspeção da API  |
| xUnit                | Testes automatizados do backend |

## Regras de negócio

| Regra                           | Detalhe                                                   |
| ------------------------------- | --------------------------------------------------------- |
| **Ativos permitidos**           | `PETR4`, `VALE3`, `VIIA4`                                 |
| **Lados aceitos**               | `C` (compra) e `V` (venda)                                |
| **Cálculo financeiro**          | `valor da ordem = quantidade × preço`                     |
| **Compra (`C`)**                | Soma o valor na exposição do ativo                        |
| **Venda (`V`)**                 | Subtrai o valor da exposição do ativo                     |
| **Limite por ativo**            | `R$ 1.000.000,00` (valor absoluto da exposição projetada) |
| **Exposição positiva/negativa** | Permitida, desde que dentro do limite absoluto            |
| **Independência entre ativos**  | Cada ativo possui exposição própria                       |
| **Ordem rejeitada por limite**  | Não altera a exposição; retorna exposição atual           |
| **Ordem inválida**              | Não altera a exposição; retorna HTTP 400 com contrato     |
| **Validação definitiva**        | Sempre no backend                                         |
| **Concorrência**                | Atualização protegida com `lock` em serviço `Singleton`   |
| **Persistência**                | Em memória (perdida ao reiniciar o backend)               |

### Validações de entrada (backend)

- `ativo`: obrigatório e pertencente aos ativos permitidos.
- `lado`: obrigatório (`C` ou `V`).
- `quantidade`: inteiro positivo, menor que `100.000`.
- `preco`: valor positivo, menor que `1.000`, com até 2 casas decimais.

## Pré-requisitos

- **.NET SDK 10.0** (projeto alvo: `net10.0`)
- **Node.js 22+** e **npm**
- Navegador web moderno
- Opcional: Visual Studio, VS Code ou terminal PowerShell

## Como executar localmente

### 1. Backend (OrderAccumulator)

```bash
cd OrderAccumulator
dotnet restore OrderAccumulator.sln
dotnet run --project OrderAccumulator.API/OrderAccumulator.API.csproj
```

API disponível em: `http://localhost:5080`  
Swagger UI: `http://localhost:5080/swagger`  
OpenAPI JSON: `http://localhost:5080/openapi/v1.json`  
Health check: `http://localhost:5080/health`

### 2. Frontend (OrderGenerator)

Em outro terminal:

```bash
cd OrderGenerator
npm install
```

Configure a URL da API criando/ajustando o arquivo `OrderGenerator/.env.local`:

```env
VITE_API_URL=http://localhost:5080
```

Execute a aplicação:

```bash
npm run dev
```

Frontend disponível em: `http://localhost:5173`

Build de produção:

```bash
npm run build
```

### 3. Executar as aplicações simultaneamente

- Terminal 1: backend (`dotnet run ...`) na porta `5080`.
- Terminal 2: frontend (`npm run dev`) na porta `5173`.
- Acesse `http://localhost:5173` no navegador.

## Contrato da API

### `POST /api/orders`

Envia uma ordem para processamento.

**Request body**

```json
{
  "ativo": "PETR4",
  "lado": "C",
  "quantidade": 100,
  "preco": 10.0
}
```

**Resposta — ordem aceita (HTTP 200)**

```json
{
  "sucesso": true,
  "exposicao_atual": 1000.0,
  "msg_erro": null
}
```

**Resposta — ordem rejeitada por limite (HTTP 200)**

```json
{
  "sucesso": false,
  "exposicao_atual": 900000.0,
  "msg_erro": "Limite de exposição financeira excedido."
}
```

**Resposta — requisição inválida (HTTP 400)**

```json
{
  "sucesso": false,
  "exposicao_atual": -2000.0,
  "msg_erro": "Quantidade deve ser um número inteiro positivo menor que 100.000."
}
```

> Observações: a API mantém o contrato `{ sucesso, exposicao_atual, msg_erro }` para respostas de negócio/validação. Quando o ativo não pode ser identificado em uma requisição inválida, `exposicao_atual` pode ser `null`. Em erro interno inesperado, a API retorna HTTP 500 com o mesmo contrato.

### `GET /api/orders/exposures`

Retorna o snapshot atual das exposições por ativo (valores reais do estado em memória).

**Resposta (HTTP 200)**

```json
{
  "PETR4": 0,
  "VALE3": 0,
  "VIIA4": 0
}
```

### `GET /health`

Verifica se a aplicação está respondendo (usado como health check no deploy).

**Resposta (HTTP 200)**

```json
{
  "status": "ok"
}
```

## Testes automatizados

### Backend (xUnit)

Arquivo principal: `OrderAccumulator/OrderAccumulator.Tests/Services/OrderAccumulatorServiceTests.cs`

Cenários cobertos:

- primeira compra e primeira venda;
- compras/vendas subsequentes;
- independência entre ativos;
- aceite no limite e rejeição acima do limite;
- rejeição quando a exposição já está no limite;
- validações (ativo, lado, quantidade, preço, payload nulo);
- múltiplas ordens válidas acumulando;
- venda tornando exposição negativa;
- concorrência (requisições simultâneas sem ultrapassar o limite);
- `GetExposures()` (estado inicial, após operações e sem alteração por ordens rejeitadas/inválidas).

Comando:

```bash
dotnet test OrderAccumulator/OrderAccumulator.sln
```

## Decisões técnicas

- **Separação frontend/backend:** responsabilidades claras e integração real via HTTP/JSON.
- **Camadas simples no backend:** `Controllers`, `Services`, `Validators` e `Models` para manter legibilidade sem sobreengenharia.
- **`decimal` para valores financeiros:** evita imprecisão de ponto flutuante.
- **Armazenamento em memória:** atende ao escopo do desafio e simplifica execução local.
- **Singleton + `lock`:** estado compartilhado com atualização atômica da exposição em cenários concorrentes.
- **Contrato de resposta consistente:** API mantém `{ sucesso, exposicao_atual, msg_erro }` em cenários de negócio/validação e também em erro interno tratado (500).
- **Endpoint `GET /api/orders/exposures`:** adicionado para carregar exposições reais na abertura/recarregamento da tela, sem dados fictícios.

## Limitações e possíveis evoluções

### Limitações atuais

- Exposição armazenada apenas em memória (reinício do backend zera os dados).
- Sem autenticação/autorização.
- Sem persistência/histórico de ordens.
- Sem observabilidade avançada (logs estruturados, métricas, tracing).

### Possíveis evoluções

- Persistência em banco de dados e histórico de ordens.
- Autenticação e controle de acesso.
- Testes de integração end-to-end (frontend + backend).
- Observabilidade e pipeline CI/CD.
- Publicação com configuração de ambientes e URLs públicas.
