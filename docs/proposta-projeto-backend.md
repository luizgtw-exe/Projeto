# Proposta de Projeto Back-end — Equipe 03: API de Controle de Estoque e Pedidos

## Equipe do Projeto e Stack Tecnológica

- Luiz Gato
- Gerson Fujimoto
- João Pedro
- Ana Julia
- [5º integrante — confirmar]
- **Stack escolhida:** C# 14 + ASP.NET Core 10 + NuGet + Entity Framework Core 10 + SQLite + xUnit.

## Resumo Executivo

A API de Controle de Estoque e Pedidos é um serviço back-end RESTful para cadastrar produtos, acompanhar quantidades disponíveis e registrar pedidos. A aplicação é desenvolvida em C# com ASP.NET Core, persiste dados relacionais em SQLite por meio do Entity Framework Core e protege operações de escrita com tokens JWT. Senhas são armazenadas como hashes PBKDF2 pelo `PasswordHasher` do ASP.NET Core Identity. A solução adota arquitetura em camadas, validação de entrada, tratamento uniforme de erros e testes automatizados xUnit, sem dependência do ecossistema Node.js.

## 1. Justificativa e Problema

- **O problema:** pequenos comércios podem manter produtos, quantidades e pedidos em planilhas distintas. Isso dificulta localizar divergências, aceitar pedidos sem estoque e consultar o histórico de vendas.
- **A solução proposta:** a API centraliza produtos e pedidos em recursos REST. A criação do pedido valida e baixa o estoque dentro de uma transação; o cancelamento de um pedido pendente devolve as quantidades uma única vez. Restrições de unicidade para e-mail e SKU ajudam a preservar a integridade.
- **Abordagem pedagógica/prática:** o projeto aplica roteamento REST, persistência relacional, autenticação stateless JWT, Clean Code em camadas e testes automatizados usando uma stack alternativa à vista em aula.
- **Exclusões iniciais:** não inclui interface web/mobile, pagamento real, emissão fiscal, controle de múltiplas filiais, deploy em nuvem, mensageria distribuída ou integração com ERP.

## 2. Objetivos do Projeto

### Objetivo geral

Desenvolver, documentar e testar uma API RESTful segura em C# e ASP.NET Core para cadastrar produtos, consultar o estoque e registrar pedidos com persistência em SQLite.

### Entregas previstas

- **Endpoints RESTful:** CRUD completo de produtos com GET, POST, PUT e DELETE; rotas de autenticação e criação, consulta e cancelamento de pedidos, com códigos HTTP semânticos.
- **Persistência de dados:** SQLite via EF Core, com índices únicos para e-mail e SKU e gravação transacional de pedido e baixa de estoque.
- **Autenticação e autorização:** registro/login, hash de senha PBKDF2 e rotas privadas protegidas por JWT Bearer. Cada usuário só consulta os próprios pedidos; a leitura do catálogo é pública.
- **Suíte de testes:** testes xUnit de domínio e integração HTTP executáveis com `dotnet test`, incluindo bloqueio sem JWT e conflito por SKU repetido.
- **Coleção HTTP e README:** coleção Postman importável e roteiro local com configuração do segredo, execução da API e demonstração.

### Limites de escopo

A API executa localmente com SQLite criado no início da aplicação. Não inclui front-end, gateway de pagamento, operação em nuvem, papéis administrativos nem exclusão física de pedidos; o histórico é mantido e pedidos pendentes podem ser cancelados.

## 3. Arquitetura em Camadas e Tecnologias

O projeto separa Controllers, serviços de aplicação, entidades/regras de domínio e infraestrutura. Controllers convertem HTTP em chamadas aos serviços; serviços aplicam os casos de uso; entidades protegem invariantes como estoque não negativo; repositórios EF Core isolam as consultas; o middleware converte erros conhecidos em respostas Problem Details.

- **Linguagem e framework web:** C# 14 + ASP.NET Core 10 — roteamento, validação de DTOs, serialização JSON, autenticação e autorização.
- **Camada de dados:** Entity Framework Core 10 + SQLite — mapeamento relacional e persistência local sem servidor externo.
- **Segurança e auth:** JWT Bearer para identidade e ASP.NET Core Identity `PasswordHasher` para derivação/hash de senha com PBKDF2.
- **Framework de testes:** xUnit + `WebApplicationFactory` + SQLite em memória para testes unitários e de integração.

## 4. Modelagem de Dados, Endpoints e Segurança

### 4.1 Entidades principais do banco de dados

- **Usuario:** `id`, `nome`, `email` (único, normalizado), `password_hash`, `criado_em`.
- **Produto:** `id`, `nome`, `sku` (único, normalizado), `descricao`, `preco`, `estoque`, `criado_em`, `atualizado_em`.
- **Pedido:** `id`, `usuario_id`, `status` (`Pending`, `Completed` ou `Cancelled`), `total`, `criado_em`.
- **ItemPedido:** `id`, `pedido_id`, `produto_id`, `nome_produto` (snapshot), `quantidade`, `preco_unitario`.

Um pedido contém um ou mais itens. Os itens preservam nome e preço aplicados no momento da compra. A relação com o usuário permite filtrar o histórico por dono. SQLite é o banco ativo; `database/schema.sql` documenta o esquema correspondente.

### 4.2 Mapa de endpoints principais

| Método e rota | Acesso | Resultado |
|---|---|---|
| `POST /api/auth/register` | Público | 201 e token; 409 se e-mail já existe |
| `POST /api/auth/login` | Público | 200 e token; 401 para credenciais inválidas |
| `GET /api/products` | Público | 200 e catálogo |
| `GET /api/products/{id}` | Público | 200 ou 404 |
| `POST /api/products` | JWT | 201; 400 validação; 401 sem token; 409 SKU duplicado |
| `PUT /api/products/{id}` | JWT | 200; 404 ou 409 |
| `DELETE /api/products/{id}` | JWT | 204; 404 se não existe; 409 se o produto consta de pedido |
| `GET /api/orders` e `GET /api/orders/{id}` | JWT | 200; pedido de outro usuário retorna 403; 404 se não existe |
| `POST /api/orders` | JWT | 201; reserva estoque; 409 quando estoque é insuficiente |
| `PATCH /api/orders/{id}/status` | JWT | 200; cancelamento de pedido pendente restaura estoque |

Chamadas protegidas enviam `Authorization: Bearer <token>`. O JWT valida emissor, audiência, assinatura e expiração; o segredo é configurado localmente no `.env` e não deve ser versionado.

### 4.3 Clean Code e tratamento de erros

- DTOs com validação impedem payloads incompletos e separam contratos HTTP das entidades persistidas.
- Nomes explícitos e serviços pequenos deixam a regra de estoque e transição de pedido fora dos Controllers.
- O middleware devolve erros JSON padronizados: 400, 401, 403, 404, 409 e 500; dados internos de exceções não são enviados em respostas 500.
- Repositórios isolam consultas EF Core. A criação do pedido usa transação para salvar pedido/itens e baixar estoque como uma operação.

## 5. Plano de Execução e Cronograma

1. **Setup e modelagem:** criar solução ASP.NET Core, definir entidades e relações, configurar SQLite e preencher esta proposta.
2. **CRUD e persistência:** implementar repositórios, serviços e rotas de produto; validar unicidade e estoque.
3. **Segurança JWT e testes:** criar registro/login, hashing PBKDF2, filtros JWT, pedidos transacionais e testes xUnit.
4. **Documentação e entrega:** finalizar README, coleção Postman, comparativo com Node.js, cinco questões comentadas e apresentação.

## 6. Critérios de Conclusão (Definição de Pronto)

A API será considerada concluída quando: (1) o CRUD de produto persistir dados; (2) criação e cancelamento de pedido mantiverem estoque consistente; (3) rotas privadas rejeitarem chamadas sem token e os pedidos forem isolados por usuário; (4) os testes automatizados executarem sem falhas; (5) o README e a coleção HTTP permitirem repetir a demonstração; (6) os quatro artefatos digitais estiverem preparados para entrega.

## 7. Considerações Finais

O projeto consolida os conteúdos da Unidade Didática VI ao demonstrar uma API RESTful com recursos bem definidos, persistência relacional, autorização por JWT, regras de negócio testáveis e separação em camadas. A implementação em C# e ASP.NET Core evidencia como esses princípios se mantêm úteis fora do ecossistema Node.js.
