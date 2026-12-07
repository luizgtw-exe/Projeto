# Artefato 3 — Comparativo Arquitetural e Questões Discursivas

**Equipe 03 — API de Controle de Estoque e Pedidos**
**Stack:** C# / ASP.NET Core 10 / EF Core / SQLite / JWT / xUnit

**Integrantes:** Luiz Gato, Gerson Fujimoto, João Pedro e Ana Julia.

## Parte A — Comparativo: ASP.NET Core e Node.js/Express

No Express, o desenvolvedor registra middleware e handlers de rota de forma explícita, usando funções JavaScript/TypeScript e escolhendo bibliotecas para validação, autenticação e acesso a dados. No ASP.NET Core, atributos dos Controllers (`[HttpGet]`, `[Authorize]`) e o pipeline de middleware compõem o roteamento e os filtros de segurança. Ambos expõem recursos HTTP, recebem JSON e retornam códigos de status; nesta API, o CRUD de produtos usa GET, POST, PUT e DELETE, com 200, 201 e 204 conforme o resultado. Produtos que já aparecem em pedidos não são removidos, para preservar o histórico. DTOs com validação automática ajudam a manter o contrato de entrada explícito.

Para persistência, Express não impõe ORM: a equipe seleciona um driver ou ferramenta como Prisma/Sequelize e configura suas convenções. No projeto C#, EF Core mapeia entidades e relações para SQLite, enquanto repositórios agrupam consultas. O serviço de pedidos abre uma transação para registrar pedido/itens e baixar estoque, evitando que apenas parte da operação seja gravada. Em ambos os ecossistemas, a integridade depende de modelagem, restrições no banco e regras de negócio bem definidas.

No Express, bibliotecas como `jsonwebtoken` costumam criar e validar JWT dentro de middlewares; nesta API, ASP.NET Core Authentication/JWT Bearer valida assinatura, emissor, audiência e expiração antes de permitir Controllers com `[Authorize]`. Ambos os fluxos são stateless e precisam de um segredo protegido. Senhas não são criptografadas para recuperação: guardamos hashes PBKDF2 pelo `PasswordHasher` do ASP.NET Core Identity. Por fim, Node dispõe de opções como Jest/Supertest, enquanto o projeto usa xUnit e `WebApplicationFactory` para testar o domínio e o pipeline HTTP real. A escolha da ferramenta muda; as responsabilidades de contrato REST, transação, autenticação e teste continuam equivalentes.

## Parte B — Cinco questões discursivas e gabarito comentado

### 1. REST e status HTTP (Objeto 552)

Uma chamada `POST /api/products` envia um produto cujo SKU já existe. Qual resposta a API deve retornar e por quê? Compare com uma criação válida e explique por que o mesmo cadastro não deve ser modelado como um `GET`.

**Gabarito comentado:** Para SKU duplicado, a API retorna `409 Conflict`, pois a requisição é compreensível, mas conflita com a unicidade do catálogo. Uma criação aceita retorna `201 Created` e pode indicar a URL do recurso com `Location`. O `GET` deve ser seguro e sem efeitos colaterais; usá-lo para cadastrar violaria a semântica HTTP, prejudicaria cache e repetição de chamadas e tornaria a intenção ambígua.

### 2. Persistência e integridade (Objetos 552 e 553)

Na criação de um pedido com dois produtos, o primeiro tem estoque suficiente e o segundo não. Explique como a API deve evitar um pedido parcialmente persistido e quais garantias vêm do serviço e do banco.

**Gabarito comentado:** A operação deve ocorrer numa transação: validar produtos e quantidades, baixar o estoque e gravar pedido/itens, confirmando tudo junto. A falta de estoque gera `409 Conflict` e a transação é descartada, preservando os valores anteriores. O serviço aplica a regra de negócio e EF Core controla a transação; índices e restrições do banco protegem integridade adicional, como SKU único. Teste de integração deve verificar a resposta e que nenhum estoque/pedido foi parcialmente alterado.

### 3. JWT e controle de acesso (Objeto 554)

Um cliente envia um JWT vencido a `POST /api/products`. Diferencie essa situação de um usuário autenticado que tenta consultar um pedido pertencente a outra conta. Explique também por que a senha armazenada não pode ser recuperada do banco.

**Gabarito comentado:** Token vencido ou ausente não autentica a chamada e resulta em `401 Unauthorized`. Um usuário autenticado que consulta um pedido alheio recebe `403 Forbidden`; um identificador sem pedido correspondente resulta em `404 Not Found`. A senha é armazenada como hash derivado (PBKDF2), não como texto reversível; no login, o sistema verifica a senha apresentada contra o hash.

### 4. Camadas e Clean Code (Objeto 555)

Ao cancelar um pedido pendente, onde devem ficar (a) a leitura do `id` e do token, (b) a regra de que só um pedido pendente pode ser cancelado, (c) a devolução da quantidade ao estoque e (d) a consulta EF Core? Justifique a separação.

**Gabarito comentado:** O Controller lê rota/claims e chama o serviço. O serviço coordena o caso de uso e chama os repositórios; a entidade `CustomerOrder` valida a transição de status, e `Product` protege a quantidade. O repositório EF Core realiza consultas e persistência. Separar essas responsabilidades evita Controllers com regra de negócio, permite testar invariantes sem HTTP e torna o acesso a dados substituível. O cancelamento é idempotente no sentido de que uma segunda tentativa não devolve estoque novamente.

### 5. Testes automatizados (Objeto 556)

Proponha um teste unitário e um teste de integração para a API. Para cada um, diga o estado inicial, ação, resultado esperado e o defeito que o teste poderia detectar.

**Gabarito comentado:** Exemplo unitário: criar `Product` com estoque 3, tentar remover 4; esperar conflito e estoque ainda em 3. Detecta violação da invariante de estoque. Exemplo de integração: sem token, chamar `POST /api/products`; esperar 401. Detecta rota sem `[Authorize]` ou configuração quebrada do middleware. Outro teste de integração registra usuário, recebe token e cria produto; espera 201 e então consulta o item. Esses testes exercitam partes diferentes: lógica de domínio isolada e contrato/pipeline/banco em conjunto.
