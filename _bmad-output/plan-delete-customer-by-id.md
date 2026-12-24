---
title: 'Remover customer por id (DELETE /v1/customers/{id})'
type: feature
ticket: ''
created: '2026-12-20'
status: in-progress
baseline_revision: '7622a913b03b3ced92d1839465bf4b9c5316e888'
route: full
route_source: auto
risk: high
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context:
  - specs/constitution.md
  - dotnet-conventions.md
  - AGENTS.md
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** A API não permite remover um customer. É preciso o `DELETE /v1/customers/{id}` com remoção física (hard delete).

**Approach:** Use case de escrita sobre a porta `ICustomerRepository`, com delete direto por id sem carregar a entidade, exposto por Minimal API sob a policy `CustomersDelete`. Sucesso: 204 e o registro ausente depois.

## Boundaries & Constraints

**Always:** hard delete, qualquer status; schema `bank`, tabela `customers`; repositório só informa se algum registro foi removido; JWT com emissor e audience por configuração; scope `customers.delete` (CONST-005, CONV-079); erro `Customer.NotFound` (CONV-021); 404 via `ResultTranslator`, sem código no corpo; sem 400 e sem 409. Divergência entre a intenção e o template de uma skill: a intenção vence e é registrada neste plano.

**Never:** soft delete; auditoria; migration; listagem, criação, atualização ou mudança na consulta por id; base legal, retenção e feature flag; log de dado pessoal (CONST-004); editar as mudanças não commitadas preexistentes (AGENTS.md, openspec/, Directory.Packages.props), salvo o que uma decisão abaixo autorizar.

**Decisões do responsável (2026-12-20):**
- Prova de "registro ausente depois": repositório falso em memória nos ApiTests, com o use case real; sem pacote novo. O `ExecuteDeleteAsync` fica sem teste automatizado.
- `Register_RestMapper_CompilesWithoutUnmappedMembers` já falha: não corrigir aqui; reportar como preexistente.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-01 | Remove existente | id existente, qualquer status, scope `customers.delete` | 204 sem corpo; registro ausente | — |
| CA-02 | Id inexistente | id sem registro | 404; nada alterado | ProblemDetails, `errors.general` com uma mensagem |
| CA-03 | Zero ou negativo | 0, -1 | 404; chega ao use case | `Customer.NotFound` |
| CA-04 | Fora da constraint | `abc`, `2147483648` | 404; use case não é chamado | padrão do roteamento |
| CA-05 | Repetição | segundo DELETE do mesmo id | 404 | `Customer.NotFound` |
| CA-06 | Sem credencial | sem token | 401; nada removido | padrão ASP.NET Core |
| CA-07 | Sem permissão | só `customers.read` | 403; nada removido | padrão ASP.NET Core |

</frozen-after-approval>

## Code Map

Caminhos sob `src/main/` salvo indicação.

- `Application/Abstractions/Repositories/Customers/ICustomerRepository.cs` -- porta; tem só leituras.
- `Infrastructure/Repositories/Customers/CustomerRepository.cs` -- injeta `IEfCoreRepository<Customer, DefaultDbContext>`; `efRepository.DbSet` dá o query.
- `Application/Features/Customers/GetCustomerById/` -- modelo de slice (request `IBaseRequest`, interface `IUseCase<,>`, use case); não alterar.
- `Domain/Errors/DomainErrors.cs` -- `CustomerError.NotFound` já existe.
- `Api/Endpoints/Customers/v1/GetCustomerByIdEndpoint.cs`, `RouteMappings.cs`, `../../RouteNames.cs` -- padrão de endpoint e registro.
- `Api/Endpoints/Extensions/ResultTranslator.cs` -- `ToIResult(Result)` já devolve 204 ou ProblemDetails; não alterar.
- `Infrastructure/Security/AuthorizationScopes.cs`, `AuthorizationPolicies.cs`, `Infrastructure/Extensions/AuthorizationExtensions.cs` -- scopes e policies.
- `Infrastructure/Extensions/AppServicesExtensions.cs` -- registro explícito de DI.
- `src/tests/ApiTests/Support/ApiWebApplicationFactory.cs` -- tokens de teste por scope; reutilizar.
- Autenticação JWT e `AuthTokenAuthentication` em appsettings já existem; nada a criar.

## Tasks & Acceptance

**Execution:** todas `[Manual]`: nenhuma skill de `skills/net` cobre escrita (use case e endpoint são só de leitura; a de repositório não altera arquivo existente).
- [ ] `Application/Abstractions/Repositories/Customers/ICustomerRepository.cs` -- adicionar `Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken)`.
- [ ] `Infrastructure/Repositories/Customers/CustomerRepository.cs` -- implementar com `ExecuteDeleteAsync` filtrado por id; `true` se linhas > 0.
- [ ] `Application/Features/Customers/DeleteCustomerById/` -- `DeleteCustomerByIdRequest`, `IDeleteCustomerByIdUseCase`, `DeleteCustomerByIdUseCase` (`Result`; `FromNotFound` quando `false`).
- [ ] `Infrastructure/Security/*.cs` e `AuthorizationExtensions.cs` -- scope `customers.delete`, policy `CustomersDelete`.
- [ ] `Infrastructure/Extensions/AppServicesExtensions.cs` -- registrar o use case.
- [ ] `Api/Endpoints/Customers/v1/DeleteCustomerByIdEndpoint.cs`, `RouteMappings.cs`, `RouteNames.cs` -- `MapDelete("{id:int}")`; declarar 204, 401, 403, 404, 500.
- [ ] `src/tests/UnitTests/Application/Features/Customers/DeleteCustomerById/` -- sucesso, not found, zero/negativo, request nulo.
- [ ] `src/tests/ApiTests/Endpoints/Customers/v1/DeleteCustomerByIdEndpointTests.cs` -- CA-01 a CA-07, citando o CA no nome; `ICustomerRepository` falso em memória e use case real.

**Acceptance Criteria:**
- CA-01 a CA-07: WHEN cada cenário da matriz ocorrer, the system shall produzir a saída da coluna esperada.

## Implementation Notes

## Plan Change Log

## Review Triage Log

## Design Notes

- Divergências do template (a intenção vence): o repositório não usa `efRepository.Delete(entity)`, que exigiria carregar a entidade; o endpoint não usa `AddDefaultResponseEndpoints()`, que documenta 400.
- Linha de base em 2026-12-20: 59 testes unitários passam; `Register_RestMapper_CompilesWithoutUnmappedMembers` (ApiTests) falha, também no `HEAD`. O `HEAD` sem as mudanças locais de pacotes nem restaura (NU1903, `Microsoft.Bcl.Cryptography`).

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos, 0 erros
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde, exceto a falha preexistente do mapper da listagem
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
