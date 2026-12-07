# API de Controle de Estoque e Pedidos

![Testes automatizados](https://github.com/luizgtw-exe/Projeto/actions/workflows/testes.yml/badge.svg?branch=main)

Projeto da Equipe 03 para o Trabalho Final de Desenvolvimento Back-end — Unidade Didática VI.

**Integrantes:** Luiz Gato, Gerson Fujimoto, João Pedro e Ana Julia.

**Stack:** C# 14, ASP.NET Core 10, EF Core 10, SQLite, JWT e xUnit. A estrutura separa Controllers, serviços de aplicação, entidades/regras de domínio, repositórios EF Core e middleware de erros. O trabalho usa a stack atribuída ao grupo e não usa Node.js.

## Requisitos

- SDK do .NET 10 instalado (`dotnet --version` deve mostrar `10.x`).
- Windows, Linux ou macOS. O banco SQLite é criado localmente no primeiro início.

## Preparar e iniciar

Na pasta raiz do repositório:

```powershell
Copy-Item .env.example .env
dotnet restore EstoquePedidos.sln
dotnet run --project src/EstoquePedidos.Api/EstoquePedidos.Api.csproj
```

A API fica em `http://localhost:5000` ou na URL indicada pelo `dotnet run`. A conexão e os valores de JWT podem ser ajustados no `.env`. O programa carrega esse arquivo ao iniciar; variáveis de ambiente já definidas no sistema têm precedência.

O segredo que vem em `.env.example` é só para demonstração local. Antes de compartilhar o projeto fora da sala, troque `Jwt__Secret` por um segredo aleatório com pelo menos 32 bytes e não envie `.env` ao Git.

## Testes automatizados

```powershell
dotnet test EstoquePedidos.sln
```

A suíte contém cinco casos xUnit: produto protegido sem token (401), registro com token seguido de criação/leitura autenticada, conflito por SKU repetido (409), bloqueio de pedido de outro usuário (403) e regra de domínio que impede estoque negativo. Os testes HTTP usam SQLite em memória e não precisam de um banco externo.

## Fluxo de demonstração

1. `POST /api/auth/register` com `name`, `email` e `password` para criar usuário e receber JWT.
2. Importe `docs/estoque-pedidos.postman_collection.json`; os scripts salvam o token, o ?ltimo produto e o ?ltimo pedido nas vari?veis da cole??o.
3. Crie um produto com `POST /api/products` e confira com `GET /api/products`.
4. Faça um pedido com `POST /api/orders`; o estoque é debitado dentro de uma transação.
5. Cancele com `PATCH /api/orders/{id}/status` e `{ "status": "Cancelled" }`; o estoque é devolvido uma vez.
6. Execute `dotnet test EstoquePedidos.sln` no terminal e mostre os resultados reais.

## Endpoints

| Método | Rota | Acesso | Resultado principal |
|---|---|---|---|
| POST | `/api/auth/register` | Público | 201 e JWT |
| POST | `/api/auth/login` | Público | 200 e JWT |
| GET | `/api/products` | Público | 200 e lista |
| GET | `/api/products/{id}` | Público | 200 ou 404 |
| POST | `/api/products` | JWT | 201 |
| PUT | `/api/products/{id}` | JWT | 200 |
| DELETE | `/api/products/{id}` | JWT | 204; 409 se j? houver item de pedido associado |
| GET | `/api/orders` | JWT, apenas do usuário | 200 |
| GET | `/api/orders/{id}` | JWT, dono do pedido | 200; 403 para outro usuário; 404 se não existe |
| POST | `/api/orders` | JWT | 201; reserva estoque |
| PATCH | `/api/orders/{id}/status` | JWT, dono do pedido | 200; cancelamento devolve estoque |

As respostas de falha seguem `application/problem+json`. São usados 400 para entrada inválida, 401 para falta/erro de autenticação, 403 para pedido de outro usuário, 404 para recurso inexistente, 409 para conflito (SKU duplicado, estoque insuficiente, transição inválida ou produto já referenciado por pedido) e 500 genérico para falhas não previstas. O `[ApiController]` também converte erros de validação de DTO em 400.

## Organização

```text
src/EstoquePedidos.Api/
  Api/Controllers/       Rotas HTTP e códigos de resposta
  Api/Middleware/        Formato global de erros
  Application/           DTOs, contratos, serviços e regras de caso de uso
  Domain/                Entidades e invariantes
  Infrastructure/        EF Core, SQLite, repositórios e JWT
tests/                   Testes xUnit de integração e domínio
database/schema.sql      Esquema SQL de referência
docs/                    Proposta e coleção Postman
entrega/                 Comparativo, questões e slides
```

## Entregáveis do grupo

- Artefato 1: [`docs/proposta-projeto-backend.md`](docs/proposta-projeto-backend.md), com os quatro nomes informados pelo grupo.
- Artefato 2: este repositório, a coleção Postman e os testes.
- Artefato 3: [`entrega/Artefato-3-Comparativo-e-Questoes.docx`](entrega/Artefato-3-Comparativo-e-Questoes.docx), com versão Markdown editável ao lado.
- Artefato 4: [`entrega/Artefato-4-Slides.pptx`](entrega/Artefato-4-Slides.pptx), 10 slides com evidência da execução de testes no GitHub Actions.

O PDF prevê o sorteio de dois apresentadores. Todos os integrantes devem conhecer a arquitetura, o banco de dados, as rotas e as regras do projeto.
