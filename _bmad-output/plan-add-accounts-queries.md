---
title: 'Consultar contas (GET /v1/accounts e /v1/accounts/{id})'
type: feature
ticket: ''
created: '2026-12-27'
status: built
baseline_revision: 'cec0fd9bada40f324e6aceac395432e51888c917'
route: full
route_source: auto
risk: high
review: quick
review_source: pinned
lenses_ran: []
review_loop_iteration: 0
context:
  - specs/constitution.md
  - dotnet-conventions.md
  - AGENTS.md
  - _bmad-output/prd-epic-accounts/prd-epic-accounts.md
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** A API não permite consultar contas, e um MCP precisa dessas consultas.

**Approach:** Duas rotas de leitura sobre `bank.accounts`, no padrão da feature de customers, geradas pelas skills de `skills/net`. Sinal de sucesso: as duas rotas respondem nos testes e a suíte passa inteira.

## Boundaries & Constraints

**Always:** tabela `bank.accounts` (`account_id` varchar(20) chave; `customer_id` varchar(20), `account_type` varchar(20), `balance_usd` numeric(12,2), `open_date` timestamp, todos anuláveis); ids são texto; policy `AccountsRead`, scope `accounts.read` (CONV-079); sem restrição por cliente; saldo nunca em log (CONST-004); dado sintético nos testes; campo vazio é omitido; `open_date` é tratada como UTC (CONV-060); branch `feat/get-accounts` a partir de `fix/customers-paged-listing`, PR empilhado sobre o #6.

**Never:** criar, editar ou remover contas; alterar o modelo de customers (PR 2); FK ou navegação no EF; lista fixa de tipos; migration; pacote novo; acesso ao banco real.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-01 | Lista sem filtro | contas existentes | 200; `data` e `pagination`, página 1 de 20, ordem por id crescente | — |
| CA-02 | Filtros | `customerId`, `accountType`, um ou ambos | só contas com os valores exatos | — |
| CA-03 | Sem resultado | cliente ou tipo inexistente | 200; `data` vazio | — |
| CA-04 | Entrada inválida | `pageSize` > 100, `page=-1`, `orderBy` diferente de `id`, filtro em branco ou com mais de 20 caracteres | 400; repositório não é chamado | ProblemDetails de validação |
| CA-05 | Por id | id existente | 200; `id`, `customerId`, `accountType`, `balanceUsd`, `openDate` | — |
| CA-06 | Id inexistente | id sem registro | 404 | `Account.NotFound` |
| CA-07 | Campos vazios | conta só com id | resposta só com `id` | — |
| CA-08 | Acesso | sem token; token sem `accounts.read` | 401; 403, nas duas rotas | padrão ASP.NET Core |

</frozen-after-approval>

## Code Map

Caminhos sob `src/main/`.

- `Application/Features/Customers/`, `Api/Endpoints/Customers/v1/` -- padrão a espelhar.
- `Domain/Errors/DomainErrors.cs` -- recebe `AccountError.NotFound`.
- `Infrastructure/Context/DefaultDbContext.cs`, `Context/Configurations/CustomerConfiguration.cs` -- schema `bank`, snake_case.
- `Infrastructure/Extensions/{AppServices,Authorization}Extensions.cs`, `Security/*.cs` -- DI e policies.
- `Infrastructure/Extensions/MapperExtensions.cs`, `Api/Program.cs` -- `AddMapper` recebe instâncias de `IRegister`; a varredura existente já cobre Application.
- `src/tests/ApiTests/Endpoints/Customers/v1/GetCustomersPagedEndpointTests.cs` -- modelo de teste com repositório falso.

## Tasks & Acceptance

**Execution:**
- [x] `[Skill create-value-object]` `Domain/ValueObjects/Money.cs` -- valor decimal e moeda; contas usam USD.
- [x] `[Skill create-entity]` `Domain/Accounts/Account.cs` -- `Id` texto obrigatório até 20; `CustomerId?`, `AccountType?`, `Money? Balance`, `DateTimeOffset? OpenDate`.
- [x] `[Manual]` `Infrastructure/Context/` -- `AccountConfiguration` (colunas `account_id`, `balance_usd`, conversões) e registro no `DefaultDbContext`.
- [x] `[Skill create-efcore-repository]` porta, repositório, filtro e builder -- `GetById` e `GetPaged`; filtros por igualdade.
- [x] `[Skill create-read-use-case]` `GetAccountById` e `GetAccountsPaged` -- `orderBy` só `Id`; inclui `DomainErrors.AccountError.NotFound` como `[Manual]`.
- [x] `[Skill create-mapper]` mapeamentos para `AccountResponse`.
- [x] `[Skill create-endpoint]` as duas rotas em `v1/accounts`.
- [x] `[Manual]` scope, policy, DI e mapper REST.
- [x] `[Manual]` testes -- CA-01 a CA-08 nas rotas; mapeamento de colunas pelo modelo do EF.

**Acceptance Criteria:**
- CA-09: The suíte shall passar inteira, com build sem avisos e format sem diferença.

## Implementation Notes

- Skills carregadas: create-value-object, create-entity, create-efcore-repository, create-read-use-case, create-mapper, create-endpoint. Arquivos conforme os templates; build, format e testes verdes.
- Divergências: `PredicateExtensions` usa bloco `extension` (CONV-098), não `this` do template; mappers seguem o nome `{Operation}Mapper` do projeto, não `{Operation}Mapping`; validator ganhou regras de filtro e recusa ordem decrescente, que a lib não aplica; guard do endpoint paginado usa `?? throw` (o analisador MA0015 recusa `ThrowIfNull`); testes de rota usam use case real e repositório falso, não mock do use case.
- Harness não cumprido à risca: não há teste unitário próprio de `GetAccountsPagedUseCase` (coberto pelos testes de rota) nem das factories `Account` e `Money`.

## Plan Change Log

## Review Triage Log

- Revisão feita pela própria sessão, sem revisor independente.
- low (patch): a conversão UTC de `open_date` não tinha teste; adicionado.

## Design Notes

- `Money` existe porque a skill de entidade proíbe `decimal` cru; a resposta expõe só o valor, como `balanceUsd`.
- Se um template de skill contrariar a matriz, a matriz vence e a divergência é registrada aqui.
- Fora do repositório: o scope `accounts.read` precisa ser criado no Auth0.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos, 0 erros
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
