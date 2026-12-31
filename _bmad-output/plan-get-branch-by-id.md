---
title: 'Consultar agência por id em GET /v1/branches/{branchId}'
type: feature
ticket: ''
created: '2026-12-31'
status: built
baseline_revision: 'bf060be1887562e057d4fa6b7285555bb235d393'
route: full
route_source: pinned
risk: low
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

**Problem:** a API não expõe agências. Não há entidade, mapeamento nem response de `bank_schema.branches`.

**Approach:** criar a consulta por id em todas as camadas, com o DDL como fonte da verdade. Sinal de sucesso: um teste do modelo EF confere coluna a coluna e `GET /v1/branches/{branchId}` devolve a agência.

DDL: `branch_id integer NOT NULL` (PK), `branch_name varchar(100)`, `city varchar(50)`, `state varchar(50)`, `opened_date date`, `ifsc_code varchar(20)`; todas as demais aceitam nulo.

## Boundaries & Constraints

**Always:** JSON `id`, `branchName`, `city`, `state`, `openedDate`, `ifscCode`; policy `BranchesRead` com scope `branches.read`; rota `{branchId:int}`; entidade sem invariantes de criação; branch `feat/get-branch-by-id` a partir de `main`.

**Never:** listagem ou escrita de agências, migration, FK ou navegação a partir de `Account`, pacote novo, acesso ao banco real, correção do `AddMapper`, push.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-02 | Agência existe | `/v1/branches/1` | 200, seis campos em `data`, `openedDate` só data | - |
| CA-03 | Campos nulos | só `branch_id` preenchido | 200, `data` só com `id` | - |
| CA-04 | Id inexistente | `/v1/branches/9` | 404 | `Branch.NotFound` |
| CA-05 | Id não numérico | `/v1/branches/abc` | 404, use case não é chamado | rota não casa |
| CA-06 | Sem permissão | sem token; sem `branches.read` | 401; 403 | - |

</frozen-after-approval>

## Code Map

Caminhos sob `src/`. Referência em todas as camadas: a fatia `GetAccountById`.

- `main/Domain/Accounts/Account.cs` -- forma da entidade (`get`-only, ctor privado, `Create` com `Result`).
- `main/Domain/Errors/DomainErrors.cs` -- só acrescentar `BranchError.NotFound`.
- `main/Infrastructure/Context/Configurations/AccountConfiguration.cs` -- forma do mapeamento; colunas saem em snake_case, só `Id` precisa de `HasColumnName`.
- `main/Infrastructure/Context/DefaultDbContext.cs` -- `ApplyConfiguration` explícito; schema padrão é `bank`, informar `bank_schema`.
- `main/Infrastructure/Extensions/AppServicesExtensions.cs` -- registro de repositório e use case.
- `main/Infrastructure/Extensions/AuthorizationExtensions.cs`, `main/Infrastructure/Security/Authorization{Policies,Scopes}.cs` -- policy e scope.
- `main/Infrastructure/Extensions/MapperExtensions.cs` -- já descobre os `IRegister` da Application; não alterar.
- `main/Api/Endpoints/{RouteNames.cs,Extensions/}` -- helpers existentes, reusar.
- `tests/UnitTests/Infrastructure/Context/AccountMappingTests.cs` -- molde do teste de mapeamento.
- `tests/ApiTests/Support/ApiWebApplicationFactory.cs` -- token de teste e host.

## Tasks & Acceptance

Tasks `[Skill]`: carregar a skill pela ferramenta Skill, seguir template e harness e registrar a conformidade em Implementation Notes. Testes primeiro nas `[Manual]`.

**Execution:**
- [x] `main/Domain/Branches/Branch.cs` -- `[Skill create-entity]` `int Id` gerado fora da aplicação (sem parâmetro), `string? BranchName`, `City`, `State`, `DateOnly? OpenedDate`, `string? IfscCode`, todas fixas, sem invariantes.
- [x] `tests/UnitTests/Infrastructure/Context/BranchMappingTests.cs` -- `[Manual]` CA-01.
- [x] `main/Infrastructure/Context/Configurations/BranchConfiguration.cs`, `DefaultDbContext.cs` -- `[Manual]` tabela, `branch_id` com `ValueGeneratedNever`, tamanhos do DDL.
- [x] `main/Application/Abstractions/Repositories/Branches/IBranchRepository.cs`, `main/Infrastructure/Repositories/Branches/BranchRepository.cs` -- `[Skill create-efcore-repository]` só `GetById`.
- [x] `main/Application/Features/Branches/{Common,GetBranchById}/`, `DomainErrors.cs`, testes do use case -- `[Skill create-read-use-case]` request com `int Id`.
- [x] `AuthorizationPolicies.cs`, `AuthorizationScopes.cs`, `AuthorizationExtensions.cs`, `AppServicesExtensions.cs` -- `[Manual]` policy, scope e DI.
- [x] `main/Api/Endpoints/Branches/v1/`, `RouteNames.cs`, `Program.cs`, `tests/ApiTests/Endpoints/Branches/v1/GetBranchByIdEndpointTests.cs` -- `[Skill create-endpoint]` cobre CA-02 a CA-06.

**Acceptance Criteria:**
- CA-01: WHEN o modelo EF é montado, the system shall mapear `bank_schema.branches` com as seis colunas, tipos, tamanhos e nulos do DDL.
- CA-07: WHEN a mudança termina, the system shall ter build sem avisos, testes verdes e format sem diferença.

## Implementation Notes

Implementado nesta sessão, sem subagente. Skills carregadas e seguidas:

- `create-entity`: `Branch.cs`. Domain: build e format verdes.
- `create-efcore-repository`: `IBranchRepository.cs`, `BranchRepository.cs`. Build e format verdes; porta sem termo de infra.
- `create-read-use-case`: fatia `Features/Branches/`, `BranchError.NotFound`, 3 testes. Build, format e testes verdes; Application sem termo de infra.
- `create-endpoint`: `Endpoints/Branches/v1/`, `RouteNames`, `Program.cs`, 7 casos de API. `IdType=int`, `IdRouteConstraint=int`. Fora do template: `branchId` no lugar de `id`. O grep do harness só acha `output.Value!` em `GetCustomersPagedEndpoint.cs`, que já existia.

`[Manual]`: `BranchConfiguration`, `DefaultDbContext`, `BranchMappingTests` (falhou antes do mapeamento), policy, scope e DI.

Verificação: build 0 avisos; format sem diferença; 33 testes de unidade e 103 de API verdes em 2 de 3 execuções. Na outra, 3 testes de Cards/Customers falharam com `TypeAdapter.Adapt was already called`, falha já registrada em `deferred-work.md`.

## Plan Change Log

## Review Triage Log

- Passagem 1 (quick): high 0, medium 1, low 3, false 0, maybe-false 0.
- low (patch): o teste do use case esperava o `Id` padrão (0); agora a entidade recebe id 1.
- low (patch): CA-03 não passava pelos mappers; teste do use case com campos nulos adicionado.
- low (patch): `BranchError.NotFound` era expression-bodied (CONV-089); agora tem corpo em bloco. Os erros vizinhos, anteriores, ficaram como estavam.
- medium (defer): testes de API intermitentes (CA-07, CONST-009), anteriores à mudança; registrado em `deferred-work.md`.

Após os ajustes: build 0 avisos, format sem diferença, 34 testes de unidade verdes. Em 10 execuções da suíte, a branch ficou verde em 4 e o commit base `bf060be` em 2; nenhuma falha em teste de Branches. CA-07 não está atendido de forma confiável.

## Design Notes

Desvio do template de `create-endpoint`: o parâmetro de rota e do handler é `branchId`, não `id`, por pedido do usuário. O request continua `new(branchId)` sobre a propriedade `Id`.

Os testes de API seguem o cenário da skill (mock do use case). Para CA-03, o mock devolve o response com campos nulos.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: zero avisos
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: verde; há falha intermitente conhecida (`TypeAdapter.Adapt was already called`), a registrar se ocorrer
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
