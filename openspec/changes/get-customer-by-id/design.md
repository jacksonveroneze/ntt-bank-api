# Design

## Context

Estado observado em `feat/get-customer-by-id` (igual à `main`; build, format e teste verdes, sem nenhum teste ainda). Motivação e escopo: ver `proposal.md`; requisitos e CAs: `specs/customers/spec.md`.

- Domain: `Enums/`, `Entities/`, `ValueObjects/` só com `.gitkeep`; `Errors/DomainErrors.cs` já traz `CustomerError.NotFound` (`Customer.NotFound`).
- Application: `IUseCase`, `IBaseRequest`, `IResponse` e `DataResponse<T>` existem; `Abstractions/Repositories/` vazio.
- Infrastructure: `DefaultDbContext` (schema `bank`, sem entidades), `AddRepository()` da lib em `AddDatabase`, naming convention snake_case, `AddMapper` com `Scan` das assemblies, `AddApplicationServices` com a região `Feature` vazia, `JsonStringEnumConverter` global, JWT com `Authority`, `Issuer` e `Audience` vindos de `AuthTokenAuthentication` (configuração).
- Api: `RouteGroupBuilderFactory`, `ResultTranslator`, `LocationBuilder`, `RouteHandlerBuilderExtensions.AddDefaultResponseEndpoints` existem; `RouteNames` só tem a constante `Route`; `Program.cs` só mapeia health checks.
- Não existe: nada de customers, `AuthorizationPolicies.CustomersRead`, scope `customers.read`, `RouteMappings` de customers.

### Arquivos preexistentes que as skills tratam como pré-requisito (nenhuma task os reescreve)

`IUseCase.cs` (contém `IBaseRequest` e `IUseCase<,>`), `IResponse.cs`, `DataResponse.cs`, `DomainErrors.cs` (o `NotFound` já existe: a skill o reutiliza e não acrescenta nada), `ResultTranslator.cs`, `LocationBuilder.cs`, `RouteGroupBuilderFactory.cs`, `RouteHandlerBuilderExtensions.cs`, `DefaultDbContext.cs`. Desvios de estilo já existentes neles (dois tipos em `IUseCase.cs`, `ToIResult` não genérico em formato clássico, `NotFound` expression-bodied) não são tocados (CONV-095; fora do escopo da task).

## Goals / Non-Goals

**Goals:** entregar `GET /v1/customers/{id}` conforme a spec, com a base mínima de customers e só o que a leitura por id precisa.

**Non-Goals:** migration, seed, escrita, listagem, `TimeProvider` registrado (nenhum ponto de orquestração cria customer nesta change), Validator (o id não tem regra de formato, e a spec proíbe 400), logging no use case (CONV-027).

## Decisions

1. **Localização.** Entidade em `Domain/Customers/Customer.cs` (namespace `NttBankApi.Domain.Customers`), porque a skill create-entity fixa `{DomainProjectDir}/{Aggregate}/{Name}.cs`; a pasta `Domain/Entities/` fica sem uso. VO em `Domain/ValueObjects/Email.cs`. Enums `Gender` e `CustomerStatus` em `Domain/Enums/`. Base: CONST-001.
2. **Vertical slice e porta por agregado.** `Application/Features/Customers/GetCustomerById/` e `Application/Abstractions/Repositories/Customers/ICustomerRepository.cs` só com `GetByIdAsync(int, CancellationToken)`; implementação `Infrastructure/Repositories/Customers/CustomerRepository.cs` sobre `IEfCoreRepository<Customer, DefaultDbContext>`. Base: CONST-001, CONST-002.
3. **Erros.** `Email.Invalid` no VO, `Customer.NameInvalid` na entidade (campos `private static readonly Error`), `Customer.NotFound` em `DomainErrors` (já existe). Base: CONV-021.
4. **Not found vira 404 por `Result`.** O use case devolve `FromNotFound`; o status vem só do `ResultTranslator` (CONV-036). O `ProblemDetails` leva `errors` de `ToDictionaryByTarget`; a spec exige `{"general": [msg]}` e nenhum código no corpo. O teste do CA-03 confere isso; se a lib devolver outra chave, é conflito spec x lib: parar e perguntar.
5. **Id.** `{id:int}` na rota (skill). Não casa: 404 por roteamento (CA-05). `0` e negativos casam e chegam ao use case, que devolve 404 (CA-04). Sem validação de id no endpoint.
6. **Resposta.** O endpoint devolve a `GetCustomerByIdResponse` da Application (CONV-037, sem DTO REST). `CustomerResponse` desempacota o e-mail para `string`. `createdAt` em UTC sai com `+00:00` porque a coluna é `timestamptz` (Npgsql devolve offset zero); enums como texto pelo conversor global. Base: CONV-070.
7. **Persistência (task [Manual]).** `CustomerConfiguration` (`IEntityTypeConfiguration<Customer>`) em `Infrastructure/Context/Configurations/`, aplicada de forma explícita em `DefaultDbContext.OnModelCreating` (CONV-042). Tabela `customers` no schema `bank`; `id` identity gerado pelo banco; `name` obrigatório, máx. 256; `email` obrigatório, máx. 100; `gender` e `status` com `HasConversion<string>()`; demais colunas obrigatórias. O e-mail é mapeado com conversor de valor (`HasConversion`): o EF não liga uma propriedade complexa ao construtor de `Customer` (verificado no apply; decisão do responsável). Na leitura, o conversor chama `Email.Create` (que sanitiza e revalida) e lança exceção se o valor gravado for inválido, sem `!` (CONV-003). Domain não muda. Base: CONV-024, CONV-084.
8. **Autorização (task [Manual]).** `AuthorizationScopes.CustomersRead = "customers.read"`, `AuthorizationPolicies.CustomersRead = "CustomersRead"` e a policy registrada em `AddAppAuthorization` com a mesma asserção de scope das existentes. As constantes `Policy` e `PolicyRead` de modelo ficam como estão. Emissor e audience já são configuração: nenhuma task. Base: CONST-005, CONV-079.
9. **DI explícito (task [Manual]).** `ICustomerRepository`, `IGetCustomerByIdUseCase` em `AddApplicationServices`, `Scoped` (CONV-041/042/043). Os `IRegister` já são descobertos pelo `Scan` existente de `AddMapper`. Nenhum pacote novo (CONV-087).
10. **Tempo.** `Customer.Create` recebe `createdAt` por parâmetro (CONV-060); o ponto de orquestração que usará `TimeProvider` virá com a change de escrita. Os testes passam um instante literal.

### Desvios deliberados do template das skills (a spec vence)

- **Email** (create-value-object): sanitiza (trim e minúsculas) antes de validar; o template só normaliza depois. Spec: "Regras dos dados".
- **Customer.name** (create-entity): trim antes de validar o tamanho; o template valida o valor recebido.
- **Customer.status**: fixado em `Inactive` no `Create`, que não recebe `status`.
- **Enums** `Gender` e `CustomerStatus` como tipos da entidade (a skill prefere VO): a spec nomeia os enums.
- **E-mail sem validação de formato** e **city, state e gender sem validação**: a spec não define regra nem código de erro para eles, e as skills proíbem inventar invariante. "Devem ser informados" é garantido por parâmetros não anuláveis no `Create`; não há CA de runtime além do CA-16.
- **Pré-requisitos de paginação** (create-read-use-case, `prerequisites.md`, Bloco A.2): `PageInfoResponse`, `PagedResponse`, `PagedRequest` e `PageInfoResponseMapper` não são criados nesta change. O GetById não os usa e a listagem está fora de escopo (`proposal.md`). Decisão do responsável no apply.

### Premissas registradas (confirmar na aprovação)

- `joinDate` entra como parâmetro do `Create`, sem regra própria (a spec o lista como obrigatório sem dizer de onde vem).
- `Id` do `Customer` não é inicializado (`int` gerado pelo banco): nos testes de unidade ele vale `0`, e o teste do use case não afirma o valor do `id`.
- CA-02 (`Active`) não tem teste de unidade no use case: `Customer.Create` só produz `Inactive`. É coberto no teste de endpoint (decisão do responsável no apply).

### Tasks dispensadas

- `create-mapper`: o mapper de `Customer` para `CustomerResponse` e o da operação saem da `create-read-use-case`.
- `write-dotnet-tests` para o use case e o endpoint: os testes saem de `create-read-use-case` e `create-endpoint`. `write-dotnet-tests` só se aplica a `Email` e `Customer`.
- Validator, `create-external-repository`, `create-refit-interface`: sem origem na spec.

### O que cada skill exige que falte no repo (vira task [Manual] anterior)

| Skill | Falta | Task |
|---|---|---|
| create-entity | enums `Gender` e `CustomerStatus`, VO `Email` | 1.1, 1.2 |
| create-efcore-repository | entidade (1.4); `DefaultDbContext` e pacote já existem | ordem |
| create-read-use-case | porta (2.1), entidade; `IBaseRequest`, `DataResponse`, `DomainErrors` já existem | ordem |
| create-endpoint | `AuthorizationPolicies.CustomersRead` e policy registrada | 3.2; `RouteNames.GetCustomerById` e `Program.cs` são acréscimos da própria skill |
| (runtime) | mapeamento EF, DI | 3.1, 3.3 |

## Risks / Trade-offs

- [Mapeamento EF nunca roda contra banco nesta change] → build e uma checagem descartável do modelo na task 3.1; prova real fica para a change da migration.
- [`ToDictionaryByTarget` pode não gerar a chave `general`] → CA-03 testa o corpo; divergência para o apply e pergunta.
- [Teste de endpoint inicia o host com a configuração de Development] → o use case é mockado e o banco não é tocado; se o host não subir sem infraestrutura, é bloqueio do apply (a `ApiWebApplicationFactory` não é editada sem task).
- [`appsettings.Development.json` versionado traz connection string] → fora do escopo; não ler nem copiar valores (CONV-055).
- [Id `0` nos testes de unidade] → o `id` é conferido só nos testes de endpoint, com o use case mockado.
