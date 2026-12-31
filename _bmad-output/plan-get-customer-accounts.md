---
title: 'Consultar contas de um cliente (GET /v1/customers/{customerId}/accounts)'
type: feature
ticket: ''
created: '2026-12-31'
status: built
baseline_revision: '425651dd7f97609b731a51d69aec1d07ef54a002'
route: full
route_source: auto
risk: medium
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

**Problem:** As contas de um cliente só saem pela listagem geral `GET /v1/accounts?customerId=`, fora do modelo recurso principal e secundário, e ela não diz se o cliente existe.

**Approach:** Criar `GET /v1/customers/{customerId}/accounts`, paginada, no padrão de `/v1/customers/{customerId}/cards`, e remover `GET /v1/accounts`. Sinal de sucesso: a rota nova devolve só as contas do cliente, a listagem antiga responde 404 e a suíte fica verde.

## Boundaries & Constraints

**Always:** cliente é o recurso principal e a rota aninhada fica em `Endpoints/Customers/v1`; `GET /v1/accounts/{accountId}` continua igual; escopo `accounts.read`, policy `AccountsRead` (CONV-079); paginação igual à de cards (página 1 de 20, máximo 100, ordem por `id` crescente); campo vazio é omitido; dado sintético nos testes (CONST-004); branch `feat/get-customer-accounts` a partir da `main`.

**Never:** filtro `accountType` na rota nova (decisão do responsável); testes de unidade (como em cards); restrição de acesso por cliente (CONV-056 segue adiada em `deferred-work.md`); mudar `/v1/customers` ou cards; mudar entidade ou mapeamento EF; migration; pacote novo.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-01 | Cliente com contas | contas do cliente | 200; `data` e `pagination`, ordem por id | — |
| CA-02 | Isolamento | contas de outro cliente ou sem cliente | não aparecem | — |
| CA-03 | Sem contas | cliente sem conta | 200; `data` vazio | — |
| CA-04 | Entrada inválida | `pageSize` > 100, `page=-1`, `orderBy` diferente de `id`, ordem decrescente | 400; repositórios não são chamados | ProblemDetails de validação |
| CA-05 | Cliente inexistente ou id não numérico | `9`, `abc` | 404 | `Customer.NotFound` para id numérico |
| CA-06 | Acesso | sem token; token sem `accounts.read` | 401; 403 | padrão ASP.NET Core |
| CA-07 | Listagem antiga | `GET /v1/accounts` | 404 | — |

</frozen-after-approval>

## Code Map

Caminhos sob `src/main/`, salvo indicação.

- `Api/Endpoints/Customers/v1/GetCardsPagedEndpoint.cs` e `Models/GetCardsPaged*.cs` -- modelo da rota aninhada.
- `Application/Features/Cards/GetCardsPaged/` -- modelo de request, use case (checa o cliente) e validator.
- `Application/Features/Accounts/GetAccountsPaged/` -- já existe; passa a ser por cliente.
- `Application/Features/Accounts/Common/Filters/AccountPagedFilter.cs` e `Infrastructure/Builders/Filters/AccountPagedFilterBuilder.cs` -- `CustomerId` hoje opcional.
- `Api/Endpoints/Accounts/v1/` -- `GetAccountsPagedEndpoint.cs`, três modelos `GetAccountsPagedRest*` e `RouteMappings.cs` (`AddGetPaged`).
- `Api/Program.cs` -- `AddMapper` recebe `GetAccountsPagedRestMapper`; muda o namespace.
- `Infrastructure/Extensions/AppServicesExtensions.cs` -- use case e validator já registrados.
- `src/tests/ApiTests/Endpoints/Accounts/v1/AccountEndpointTests.cs` -- testa listagem e por id.
- `src/tests/ApiTests/Endpoints/Customers/v1/GetCardsPagedEndpointTests.cs` -- modelo dos testes.

## Tasks & Acceptance

**Execution:**
- [x] `[Manual]` `Application/Features/Accounts/GetAccountsPaged/` -- `CustomerId` obrigatório no request, checagem do cliente no use case, ajuste do validator.
- [x] `[Manual]` `AccountPagedFilter` e `AccountPagedFilterBuilder` -- `CustomerId` obrigatório e sempre aplicado; sai `AccountType`.
- [x] `[Manual]` `Api/Endpoints/Customers/v1/` -- `GetAccountsPagedEndpoint.cs`, modelos REST e `RouteMappings.cs`.
- [x] `[Manual]` `Api/Endpoints/Accounts/v1/` e `Api/Program.cs` -- apagar a listagem antiga e ajustar o mapper.
- [x] `[Manual]` `src/tests/ApiTests/Endpoints/` -- criar `Customers/v1/GetAccountsPagedEndpointTests.cs` (CA-01 a CA-07, CONST-003) e deixar em `AccountEndpointTests.cs` só o por id.

**Acceptance Criteria:**
- CA-08: The suíte shall passar, com build sem avisos e format sem diferença.

## Implementation Notes

- Saíram do validator as regras de `customerId` e `accountType`; `customerId` sem cliente cai no 404, como em cards.
- Verificado: restore, build (0 avisos), test (12 unidade, 47 API) e format sem diferença.

## Plan Change Log

## Review Triage Log

Passo 1 (quick): high 0, medium 1, low 1, false 1, maybe-false 0.

| Achado | Veredito | Rota | Evidência |
|---|---|---|---|
| ApiTests intermitentes: uma execução verde não garante a suíte (CA-08) | medium | defer | Reproduzido aqui: 2 falhas em 7 execuções, ambas em `GetCustomersPagedEndpointTests`, fora do diff. Causa provável já registrada (`AddMapper` altera `GlobalSettings`), não reconfirmada. |
| `customerId` 0 ou negativo dá 404 em vez de 400 (CONV-038) | low | reject | Confirmado: custa uma consulta e responde 404, como em cards. Corrigir exigiria regra nova para um caso sem efeito prático. |
| Sem teste de unidade (CONV-051) | false | reject | A intenção aprovada pelo responsável exclui testes de unidade, e a precedência das convenções permite a instrução explícita. |

## Design Notes

- O nome `GetAccountsPaged` é mantido, como `GetCardsPaged` sob clientes.
- O filtro nunca fica sem cliente: ignorá-lo devolveria contas de outros clientes.
- Remover `GET /v1/accounts` quebra quem ainda o consome.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos, 0 erros
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
