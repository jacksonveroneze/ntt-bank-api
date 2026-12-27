---
title: 'Corrigir a listagem de customers (GET /v1/customers)'
type: bugfix
ticket: ''
created: '2026-12-27'
status: built
baseline_revision: 'c894973b6bc4baa80673e9b1e17b2fc97d2e9025'
route: full
route_source: auto
risk: medium
review: quick
review_source: pinned
lenses_ran: []
review_loop_iteration: 0
context:
  - specs/constitution.md
  - dotnet-conventions.md
  - AGENTS.md
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** `GET /v1/customers` não tem o use case, o validator nem o mapper REST registrados, e o teste de compilação do mapper falha, deixando o CI da `main` vermelho.

**Approach:** Registrar as três peças explicitamente, tornar o mapper REST autossuficiente e cobrir a rota com testes que usam as peças reais. Sinal de sucesso: a rota responde 200 nos testes e a suíte inteira passa.

## Boundaries & Constraints

**Always:** registro novo explícito, sem varredura de assembly (CONV-042); contrato atual da rota preservado; mesma policy `CustomersRead` (CONV-079); dado sintético nos testes (CONST-004); branch `fix/customers-paged-listing` a partir de `main`; PR próprio (1 de 2).

**Never:** alinhar `Customer` à tabela `bank.customers` (PR 2); Accounts; segredo em `appsettings.Development.json`; remover os `Scan` já existentes; pacote novo; commitar `_bmad-output/prd-epic-accounts/`; merge ou push em `main`.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-01 | Sem query string | 2 registros, scope `customers.read` | 200; `data` com 2; `pagination` com `page` 1 e `pageSize` 20 | — |
| CA-02 | Sem registros | repositório vazio | 200; `data` vazio | — |
| CA-03 | Filtros | `gender` e `status` na query | chegam ao repositório | — |
| CA-04 | Entrada inválida | `pageSize=101`, `page=-1`, `orderBy=x` | 400; repositório não é chamado | ProblemDetails de validação |
| CA-05 | Sem credencial | sem token | 401; repositório não é chamado | padrão ASP.NET Core |
| CA-06 | Sem permissão | só `customers.delete` | 403; repositório não é chamado | padrão ASP.NET Core |

</frozen-after-approval>

## Code Map

- `src/main/Infrastructure/Extensions/AppServicesExtensions.cs` -- registro explícito; falta a listagem.
- `src/main/Infrastructure/Extensions/MapperExtensions.cs` -- `AddMapper` faz `Scan` de Infrastructure e Application; ignora o parâmetro `assembly`; o projeto Api fica de fora.
- `src/main/Api/Program.cs` -- único ponto que enxerga o mapper REST.
- `src/main/Api/Endpoints/Customers/v1/Models/GetCustomersPagedRestMapper.cs` -- não compila isolado.
- `src/main/Api/Endpoints/Customers/v1/GetCustomersPagedEndpoint.cs` -- handler pronto; não alterar.
- `src/tests/ApiTests/Support/ApiWebApplicationFactory.cs` -- tokens por scope; reutilizar.
- `src/tests/ApiTests/Endpoints/Customers/v1/DeleteCustomerByIdEndpointTests.cs` -- modelo de repositório falso em memória.

## Tasks & Acceptance

**Execution:** todas `[Manual]`: ajustam arquivos existentes, o que as skills de `skills/net` não cobrem.
- [x] `src/tests/ApiTests/Endpoints/Customers/v1/GetCustomersPagedEndpointTests.cs` -- CA-01 a CA-06, com o CA no nome; escrever antes e ver falhar.
- [x] `src/main/Infrastructure/Extensions/AppServicesExtensions.cs` -- registrar `IGetCustomersPagedUseCase` e `IValidator<GetCustomersPagedRequest>`.
- [x] `src/main/Infrastructure/Extensions/MapperExtensions.cs` e `src/main/Api/Program.cs` -- `AddMapper` recebe instâncias de `IRegister` e aplica cada uma; `Program` passa o mapper REST.
- [x] `src/main/Api/Endpoints/Customers/v1/Models/GetCustomersPagedRestMapper.cs` -- declarar os mapeamentos dos tipos aninhados até o teste existente passar.

**Acceptance Criteria:**
- CA-07: The suíte shall passar inteira, com build sem avisos e format sem diferença.

## Implementation Notes

- Testes antes da correção: 7 falhas; depois: UnitTests 65/65, ApiTests 29/29, build sem avisos e format sem diferença.
- Hipótese do mapper confirmada: bastou declarar os dois tipos aninhados.

## Plan Change Log

## Review Triage Log

- Revisão feita pela própria sessão, sem subagente independente.
- low (patch): o CA-01 só contava itens; passou a conferir `name` e `email`.

## Design Notes

- Os testes de rota usam use case, validator e mappers reais; só o repositório é falso. A skill `create-endpoint` sugere mock do use case, mas isso esconderia o defeito corrigido aqui.
- Hipótese a confirmar na implementação: o mapper REST falha por faltar `PageInfoResponse` e `CustomerResponse` para si mesmos, exigidos por `RequireExplicitMapping`.
- A rota continuará sem funcionar contra o banco real até o PR 2, porque o modelo não corresponde à tabela.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos, 0 erros
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
