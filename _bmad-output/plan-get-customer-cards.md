---
title: 'Consultar cartões de um cliente (GET /v1/customers/{customerId}/cards)'
type: feature
ticket: ''
created: '2026-12-27'
status: built
baseline_revision: '70baf4414730c6de0061064c981bf90423b3e898'
route: full
route_source: pinned
risk: high
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context:
  - specs/constitution.md
  - dotnet-conventions.md
  - AGENTS.md
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** A API não permite consultar os cartões de um cliente.

**Approach:** Rota de leitura paginada `GET /v1/customers/{customerId}/cards` sobre `bank.cards`, ligada ao cliente por `bank.accounts.customer_id`. Sinal de sucesso: a rota devolve só os cartões das contas do cliente, coberta por testes de rota, com a suíte verde.

## Boundaries & Constraints

**Always:** tabela `bank.cards` (`card_id` varchar(20) chave; `account_id` varchar(20), `card_type` varchar(20), `expiration_date` timestamp, anuláveis); ids são texto; `card_id` é identificador interno e sai inteiro; `expiration_date` tratada como UTC (CONV-060); campo vazio é omitido; scope `cards.read`, policy `CardsRead`, sem restrição por cliente (CONV-079); dado sintético nos testes (CONST-004); paginação igual a `/v1/accounts`; branch `feat/get-customer-cards` a partir da `main`; o format de `Account.cs` é corrigido neste PR.

**Never:** testes de unidade (decisão do responsável, prevalece sobre CONV-051); restaurar os testes ou o `ToString()` removidos em `70baf44`; criar, editar ou remover cartões; filtros por tipo ou validade; migration; pacote novo; FK ou navegação no EF; acesso ao banco real.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-01 | Cliente com cartões | cartões em uma ou mais contas | 200; `data` e `pagination`, página 1 de 20, ordem por id crescente | — |
| CA-02 | Isolamento | cartões de outro cliente ou sem `account_id` | não aparecem | — |
| CA-03 | Sem cartões | cliente sem conta, ou contas sem cartão | 200; `data` vazio | — |
| CA-04 | Entrada inválida | `pageSize` > 100, `page=-1`, `orderBy` diferente de `id`, ordem decrescente, `customerId` em branco ou > 20 | 400; repositórios não são chamados | ProblemDetails de validação |
| CA-05 | Cliente inexistente | id sem registro | 404 | `Customer.NotFound` |
| CA-06 | Campos vazios | cartão sem `card_type` e sem `expiration_date` | resposta com `id` e `accountId` | — |
| CA-07 | Acesso | sem token; token sem `cards.read` | 401; 403 | padrão ASP.NET Core |

</frozen-after-approval>

## Code Map

Caminhos sob `src/main/`.

- `Domain/Accounts/Account.cs` -- modelo de entidade com id texto; o `.` final do construtor (linha 18) quebra o format.
- `Infrastructure/Context/Configurations/AccountConfiguration.cs` -- copiar a conversão UTC de `OpenDate`.
- `Infrastructure/Context/DefaultDbContext.cs` -- registrar `CardConfiguration`; schema `bank`.
- `Application/Abstractions/Repositories/Accounts/IAccountRepository.cs` -- ganha a busca dos ids de conta do cliente.
- `Application/Abstractions/Repositories/Customers/ICustomerRepository.cs` -- `GetByIdAsync` checa o cliente.
- `Application/Features/Accounts/GetAccountsPaged/` -- padrão de request, validator, mapper e use case.
- `Api/Endpoints/Accounts/v1/GetAccountsPagedEndpoint.cs` e `Models/` -- padrão do endpoint paginado e mappers REST.
- `Api/Endpoints/Customers/v1/RouteMappings.cs` -- encadear a nova rota.
- `Api/Program.cs` -- incluir o mapper REST em `AddMapper`.
- `Infrastructure/Security/`, `Extensions/{Authorization,AppServices}Extensions.cs` -- policy e DI explícito.
- `src/tests/ApiTests/Support/ApiWebApplicationFactory.cs` -- base dos testes de rota.

## Tasks & Acceptance

**Execution:**
- [x] `[Manual]` `Domain/Accounts/Account.cs` -- corrigir só o espaço em branco.
- [x] `[Skill create-entity]` `Domain/Cards/Card.cs` -- `Id`, `AccountId?`, `CardType?`, `ExpirationDate?`.
- [x] `[Manual]` `Infrastructure/Context/` -- `CardConfiguration` (colunas explícitas) e registro no `DbContext`.
- [x] `[Skill create-efcore-repository]` porta, `CardRepository`, filtro e builder -- `GetPaged`; filtro `AccountIds`: `AccountId` contido na lista.
- [x] `[Manual]` `IAccountRepository` e `AccountRepository` -- ids das contas do cliente, via `GetAllAsync`.
- [x] `[Manual]` `Application/Features/Cards/GetCardsPaged/` -- use case (cliente, contas, cartões), validator, response e mappers; a skill de leitura não cobre três portas.
- [x] `[Manual]` `Api/Endpoints/Customers/v1/` -- rota aninhada (fora do template de `create-endpoint`) e modelos REST.
- [x] `[Manual]` scope, policy, DI e mapper.
- [x] `[Manual]` `src/tests/ApiTests/Endpoints/Customers/v1/GetCardsPagedEndpointTests.cs` -- CA-01 a CA-07 (CONST-003).

**Acceptance Criteria:**
- CA-08: The suíte shall passar inteira, com build sem avisos e format sem diferença.

## Implementation Notes

- `create-entity` (`Domain/Cards/Card.cs`): template seguido; `Id` é texto recebido pelo `Create` (como o id forte da tabela do template); sem invariantes. Build e format do Domain verdes.
- `create-efcore-repository` (só `GetPaged`): porta, `CardRepository`, `CardPagedFilter` e `CardPagedFilterBuilder` criados; `FilterBuilder` reusado. Build e format verdes; porta sem tipo de infra.
- Fora do template: o filtro `AccountIds` é sempre aplicado, inclusive vazio ou nulo (CA-02, CA-03); ignorá-lo quando vazio devolveria cartões de outros clientes.
- `CardResponse` e seu mapper ficam em `Features/Cards/Common/`, como em `Accounts`.
- CA-05: o corpo do 404 traz só a mensagem de `Customer.NotFound`, não o código (`ResultTranslator` existente); o teste confere a mensagem.
- Comandos: restore, build (0 avisos), test (9 de unidade e 15 de rota, verdes), format sem diferença.
- Não verificado: mapeamento de `cards` e tradução das consultas para SQL (testes não usam o EF real).

## Plan Change Log

## Review Triage Log

Passo 1 (quick): high 1, medium 0, low 1, false 1, maybe-false 0.

| Achado | Veredito | Rota | Evidência |
|---|---|---|---|
| Quem tem `cards.read` lê cartões de qualquer cliente (CONV-056) | high | defer | Confirmado no use case, que só checa se o cliente existe. A intenção exclui a restrição por cliente (decisão do responsável, pergunta 3); exceção a CONV-056 registrada aqui. |
| 404 sem o código `Customer.NotFound` no corpo (CA-05) | false | reject | O use case retorna o erro `Customer.NotFound`; o corpo é o do `ResultTranslator`, igual ao das outras rotas, e nenhum requisito pede o código no corpo. |
| Texto vazio em `card_type` sai como `""` (CA-06) | low | reject | Só `null` é omitido. O CA-06 trata de coluna sem valor; normalizar texto vazio exigiria código a mais para um dado não observado. |

## Design Notes

- Duas consultas (ids das contas, depois cartões) em vez de subconsulta: os testes de rota substituem só `IEfCoreRepository` por listas em memória e executam os repositórios reais, o que prova o CA-02 sem teste de unidade nem pacote novo.
- `Card.Create` recebe o `id` (chave não gerada pela aplicação). `Account` e `Customer` não recebem: nos testes, o id deles é definido por reflexão.
- O mapeamento de colunas de `cards` fica sem teste: exigiria teste de unidade ou banco.
- `openspec/` não existe no repositório; segue o fluxo dos planos anteriores.
- Fora do repositório: criar o scope `cards.read` no Auth0.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos, 0 erros
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
