---
title: 'Alinhar customers à tabela bank_schema.customers'
type: bugfix
ticket: ''
created: '2026-12-31'
status: built
baseline_revision: 'd999bdcf110ee135fd21f8a450180610d8bb8981'
route: full
route_source: pinned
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

**Problem:** o modelo de `Customer` não corresponde à tabela real (chave, colunas, nulos, tamanhos e schema), então as rotas de customers não funcionam contra o banco.

**Approach:** ajustar entidade, mapeamento, filtro, responses e rotas à tabela. Sinal de sucesso: o teste do modelo EF confere coluna a coluna e a suíte passa.

## Boundaries & Constraints

**Always:**
- Tabela `bank_schema.customers`: `customer_id` integer PK; `name` varchar(100); `gender` varchar(10); `date_of_birth` date; `city` e `state` varchar(50); `phone` varchar(15); `email` varchar(100); `occupation` varchar(50); `annual_income` numeric(14,2); `join_date` date; `credit_score` integer. Só a chave é obrigatória.
- `gender` guarda `Male`, `Female` ou `Other`.
- Listagem e consulta por id devolvem os 12 campos.
- `orderBy` aceita somente `id`, em ordem crescente.
- Dado sintético nos testes (CONST-004); policies atuais mantidas.

**Never:** alterar accounts, a feature de cards além do necessário para o id `int` na rota do cliente, ou o schema padrão `bank`; migration; pacote novo; corrigir a persistência do DELETE (tarefa separada); push.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-02 | Cliente completo | consulta por id | 200 com os 12 campos | — |
| CA-03 | Só `customer_id` | consulta e listagem | 200; demais campos nulos | — |
| CA-04 | Listagem | há clientes | cada item com os 12 campos; filtro `gender` aplicado | — |
| CA-05 | Ordenação inválida | `orderBy=name` ou decrescente | 400 | ProblemDetails de validação |
| CA-06 | Cartões do cliente | cliente com contas | comportamento atual | 404 se cliente não existe |
| CA-08 | id não numérico | rotas de customers | 404 | padrão ASP.NET Core |

</frozen-after-approval>

## Code Map

- `src/main/Domain/Customers/Customer.cs` -- `string Id`, `CreatedAt`, `Status`; `Create` exige nome até 256.
- `src/main/Domain/Accounts/Account.cs` -- modelo de entidade com campos anuláveis; não alterar.
- `src/main/Infrastructure/Context/Configurations/CustomerConfiguration.cs` -- sem nome de coluna na chave; `ToEmail` reaproveitável.
- `src/main/Infrastructure/Extensions/DatabaseExtensions.cs` -- snake case gera os demais nomes; não alterar.
- `src/main/Infrastructure/{Repositories/Customers,Builders/Filters}` -- id `string`; filtro por `Status`.
- `src/main/Application/Features/Customers/` -- response, mappers, validator, três use cases.
- `src/main/Application/Features/Cards/GetCardsPaged/` -- usa o id do cliente; `IAccountRepository.GetIdsByCustomerIdAsync(string)` não muda.
- `src/main/Api/Endpoints/Customers/v1/` -- rotas e modelos REST.
- `src/tests/ApiTests/Endpoints/Customers/v1/GetCardsPagedEndpointTests.cs` -- modelo de teste com repositório em memória; ids `CUST-1`.
- `git show 70baf44^:src/tests/...` -- testes removidos de consulta e listagem, úteis como referência.

## Tasks & Acceptance

**Execution:** todas `[Manual]` (ajuste de arquivo existente). Testes primeiro.
- [x] `src/tests/UnitTests/Infrastructure/Context/CustomerMappingTests.cs` -- modelo EF: schema, tabela, colunas, tamanhos, precisão (CA-01).
- [x] `src/tests/ApiTests/Endpoints/Customers/v1/` -- consulta por id e listagem (CA-02 a CA-05, CA-08); ajustar o teste de cartões (CA-06).
- [x] `src/tests/UnitTests/Domain/Customers/CustomerTests.cs` -- novo modelo, nome até 100.
- [x] `src/main/Domain/Customers/Customer.cs` -- `int Id` e os 11 campos anuláveis; apagar `Domain/Enums/CustomerStatus.cs`.
- [x] `CustomerConfiguration.cs` -- `ToTable("customers", "bank_schema")`, `customer_id`, `ValueGeneratedNever`, todas as propriedades.
- [x] `ICustomerRepository`, `CustomerRepository` -- id `int`.
- [x] `CustomerPagedFilter`, `CustomerPagedFilterBuilder` -- sem `Status`.
- [x] `CustomerResponse`, `CustomerResponseMapper` -- 12 campos, e-mail nulo tratado.
- [x] `GetCustomersPaged` (request, validator, mapper), `GetCustomerById`, `DeleteCustomerById` -- sem `Status`, id `int`.
- [x] `GetCardsPaged` -- `CustomerId` `int`; converter para texto ao consultar contas.
- [x] `src/main/Api/Endpoints/Customers/v1/` -- `{id:int}`, `{customerId:int}/cards`, modelos REST sem `Status`.

**Acceptance Criteria:**
- CA-01: WHEN o modelo EF é inspecionado, the system shall corresponder coluna a coluna à tabela.
- CA-07: WHEN a verificação roda, the system shall ter build sem avisos, testes verdes e format sem diferença.

## Implementation Notes

- Implementado nesta sessão, sem subagente (autorizado só para a revisão).
- Testes escritos antes do código. Depois: UnitTests 10/10, ApiTests 25/25, build sem avisos, format sem diferença.
- Campos nulos são omitidos do JSON (comportamento já existente), não enviados como `null`.

## Plan Change Log

## Review Triage Log

- Passagem 1 (quick): high 0, medium 0, low 0, false 0, maybe-false 1.
- maybe-false (defer; seria medium): linha com `email` vazio ou só espaços não é lida, porque `ToEmail` lança. O código confirma o comportamento; falta saber se a tabela tem esse dado (`select count(*) from bank_schema.customers where trim(email) = ''`).

## Design Notes

- `Create` continua exigindo nome (até 100); as demais propriedades são anuláveis. A leitura do EF não passa por `Create`.
- `annual_income` como `decimal?`: a coluna não informa moeda, então não usa `Money`.
- Contrato muda: saem `createdAt`, `status` e o filtro `status`.
- Accounts fica para depois: a coluna `accounts.customer_id` é `integer` e o código a trata como texto; contra o banco real, a rota de cartões deve falhar até esse ajuste (inferido, não executado).
- O usuário autorizou um subagente para a revisão `quick`.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos, 0 erros
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
