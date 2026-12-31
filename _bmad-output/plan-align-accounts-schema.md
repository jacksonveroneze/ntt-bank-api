---
title: 'Alinhar accounts à tabela bank_schema.accounts'
type: bugfix
ticket: ''
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
baseline_revision: 'df40fe5ca19c9e42b5f095df2bae3f69202c306c'
route: full
context:
  - specs/constitution.md
  - dotnet-conventions.md
  - AGENTS.md
---

## Intent

**Problem:** o modelo de `Account` não corresponde à tabela real (schema, tipo da chave, colunas, tipos e tamanhos).

**Approach:** ajustar entidade, mapeamento, filtro, repositório, requests, responses e rotas à tabela. Sinal de sucesso: um teste do modelo EF confere coluna a coluna e a suíte passa.

## Diferenças

| Coluna | Banco | Código hoje | Ajuste |
|---|---|---|---|
| schema | `bank_schema` | `bank` (padrão do contexto) | `ToTable("accounts", "bank_schema")` |
| `account_id` | integer, PK | `string`, máx. 20 | `int`, `ValueGeneratedNever` |
| `customer_id` | integer null | `string?` | `int?` |
| `branch_id` | integer null | não existe | `int? BranchId` |
| `account_type` | varchar(30) | máx. 20 (mapeamento e validator) | 30 |
| `balance` | numeric(14,2) | coluna `balance_usd`, (12,2) | coluna `balance`, (14,2) |
| `open_date` | date | `DateTimeOffset?`, timestamp com conversão | `DateOnly?`, sem conversão |
| `status` | varchar(20) | não existe | `string? Status` |

## Decisões

Confirmadas pelo usuário em 2026-12-31.

1. Saldo na resposta: `balanceUsd` vira `balance`.
2. Manter somente o que está no DDL: `Balance` é `decimal?`, sem `Money` e sem moeda.
3. `status`: texto livre, sem enum.
4. Filtros: só `customerId` (maior que zero) e `accountType`.
5. Branch criada a partir de `fix/align-customers-schema`.

Cards: o DDL não foi informado; o modelo de `Card` fica fora.

## Tasks

Todas `[Manual]` (ajuste de arquivo existente). Testes primeiro. Caminhos sob `src/`.

- [x] `tests/UnitTests/Infrastructure/Context/AccountMappingTests.cs` -- schema, tabela, chave, colunas, tipos e nulos (CA-01).
- [x] `tests/ApiTests/Endpoints/Accounts/v1/AccountEndpointTests.cs` -- listagem, filtros, consulta por id, 400, 404, 401/403 (CA-02 a CA-08). Base: o arquivo removido em `70baf44`.
- [x] `tests/ApiTests/Endpoints/Customers/v1/GetCardsPagedEndpointTests.cs` -- contas com id e cliente `int` (CA-09).
- [x] `main/Domain/Accounts/Account.cs` -- tipos novos, `decimal? Balance`, `BranchId`, `Status`, `Create` e construtor. `Money.cs` permanece no repositório.
- [x] `main/Infrastructure/Context/Configurations/AccountConfiguration.cs` -- conforme a tabela acima.
- [x] `main/Application/Abstractions/Repositories/Accounts/IAccountRepository.cs` e `main/Infrastructure/Repositories/Accounts/AccountRepository.cs` -- ids `int`.
- [x] `AccountPagedFilter`, `AccountPagedFilterBuilder` -- `CustomerId` `int?`.
- [x] `AccountResponse`, `AccountResponseMapper` -- `id`, `customerId`, `branchId`, `accountType`, `balance`, `openDate`, `status`.
- [x] `GetAccountByIdRequest` -- `Id` `int`.
- [x] `GetAccountsPagedRequest`, `GetAccountsPagedValidator` -- `CustomerId` `int?`; `accountType` até 30.
- [x] `main/Api/Endpoints/Accounts/v1/` -- rota `{id:int}`; `GetAccountsPagedRestRequest.CustomerId` `int?`.
- [x] `GetCardsPagedUseCase` -- passar o id do cliente como `int`; converter os ids das contas para texto ao consultar cartões.

## Acceptance Criteria

- CA-01: o modelo EF corresponde coluna a coluna à tabela.
- CA-02: a listagem devolve os 7 campos, ordenada por id numérico.
- CA-03: filtros `customerId` e `accountType` por valor exato.
- CA-04: entrada inválida (inclui `customerId` não numérico e `accountType` com 31 caracteres) devolve 400.
- CA-05: consulta por id devolve os 7 campos.
- CA-06: id inexistente ou não numérico devolve 404.
- CA-07: campo nulo é omitido da resposta.
- CA-08: sem token, 401; sem `accounts.read`, 403.
- CA-09: a consulta de cartões por cliente mantém o comportamento.
- CA-10: build sem avisos, testes verdes, format sem diferença.

## Boundaries

Fora: migration, FK ou navegação no EF, `branches`, escrita de contas, modelo de `Card`, schema padrão do contexto, pacote novo, acesso ao banco real.

## Impacto

Muda o contrato: ids viram número, `balanceUsd` vira `balance`, `openDate` vira só data, entram `branchId` e `status`. Consumidores (o PRD cita um MCP) precisam ajustar.

## Verification

- `dotnet restore src/NttBank.Api.slnx`
- `dotnet build src/NttBank.Api.slnx --no-restore`
- `dotnet test src/NttBank.Api.slnx --no-build`
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore`

## Review Triage Log

- Passagem 1 (quick): high 0, medium 0, low 1, false 1, maybe-false 0.
- false (rejeitado): `customerId` em branco viraria "sem filtro". O caso `?customerId=` e o `?customerId=%20` foram adicionados ao teste de CA-04 e os dois devolvem 400 sem consultar o repositório.
- low (patch): o PRD de accounts ainda descrevia tipo até 20, saldo em USD, data em UTC e os campos antigos; atualizado.
