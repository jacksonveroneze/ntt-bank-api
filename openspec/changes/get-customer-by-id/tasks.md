# Tasks

Regras gerais do apply (AGENTS.md e `openspec/config.yaml`): task `[Skill]` carrega a skill pela ferramenta Skill e segue template, regras e harness; depois do código roda `git status` e registra aqui o relatório de conformidade (arquivos criados, itens do harness, trechos fora do template com a origem na spec). Antes de marcar concluída, roda build, test e format e registra os comandos. Tasks `[Manual]` só da lista fechada, com a justificativa em uma linha. Desvios do template: `design.md`, "Desvios deliberados".

Autorização prévia para as tasks `write-dotnet-tests` (1.3 e 1.5): a aprovação desta change autoriza escrever o arquivo de teste de destino indicado em cada task. Comando de build informado: `dotnet build src/NttBank.Api.slnx --no-restore`.

## 1. Domain

- [x] 1.1 `[Manual]` Criar os enums `Gender` (`Other`, `Male`, `Female`) e `CustomerStatus` (`Active`, `Inactive`), um arquivo por tipo, em `src/main/Domain/Enums/`, namespace `NttBankApi.Domain.Enums`. Justificativa: enums estão na lista fechada de `[Manual]`. Base: CONV-011/012/013. Verificação: `dotnet build src/NttBank.Api.slnx --no-restore` sem warning e `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` sem diferença.
- [x] 1.2 `[Skill: create-value-object]` Criar o VO de e-mail. Inputs: `Name=Email`; `Fields=Value (string)`; `Invariantes`: (a) sanitizar antes de validar, com trim e conversão para minúsculas (desvio do template, spec "Regras dos dados"); (b) vazio após a sanitização: erro `Email.Invalid`; (c) mais de 100 caracteres após a sanitização: erro `Email.Invalid`. Sem validação de formato e sem regex (não pedidas). `ToString()` mascarado (PII, CONV-054). Arquivo: `src/main/Domain/ValueObjects/Email.cs`. Base: CONST-004. Verificação: harness da skill (build e format do Domain).
  - Relatório de conformidade (create-value-object):
    - Arquivo criado: `src/main/Domain/ValueObjects/Email.cs` (namespace `NttBankApi.Domain.ValueObjects`). Nenhum sobrescrito.
    - Harness: `sealed record`, construtor `private`, `Create` retorna `Result<Email>`, `Error` `private static readonly` `Email.Invalid`, guard clauses com chaves, `ToString` mascarado, sem regex, sem pacote.
    - Fora do template: sanitização (trim e minúsculas) antes de validar (spec "E-mail do customer é sanitizado e validado"; design, desvios); um único `Error` para as duas invariantes (mesmo código na spec); máscara total `***`, pois não há validação de formato que garanta `@` (CONV-054).
    - Comandos: `dotnet build src/main/Domain/Domain.csproj --no-restore`, `dotnet format src/main/Domain/Domain.csproj --verify-no-changes --no-restore`, build, test (ainda sem testes) e format da solution: sem erro.
- [x] 1.3 `[Skill: write-dotnet-tests]` Testes do `Email`, cobrindo CA-12, CA-13, CA-14 e CA-15 (nomes citam o CA, CONST-003). Classe alvo: `src/main/Domain/ValueObjects/Email.cs`. Projeto de testes: `src/tests/UnitTests`. Arquivo de destino: `src/tests/UnitTests/Domain/ValueObjects/EmailTests.cs`. Critérios: CA-12 (`"  Ana@Example.com "` vira `ana@example.com`), CA-13 (`"   "` falha `Email.Invalid`), CA-14 (101 caracteres falha `Email.Invalid`), CA-15 (100 caracteres tem sucesso). Verificação: `dotnet test src/NttBank.Api.slnx` com os testes verdes.
  - Relatório de conformidade (write-dotnet-tests):
    - Arquivo criado: `src/tests/UnitTests/Domain/ValueObjects/EmailTests.cs`. Nenhum outro alterado. Autorização: prévia, pela aprovação da change.
    - Harness: CA-12 a CA-15 com um teste cada, AAA, sem lógica, sem mocks, falha conferida por tipo e `Code`; `!` só em teste (CONV-003).
    - Fora do template: namespace `NttBankApi.UnitTests.Domain.ValueObjects` (RootNamespace do projeto e pasta, CONV-013); comentário citando o CA (CONST-003); método síncrono, pois `Create` é síncrono.
    - Comandos: `dotnet build src/NttBank.Api.slnx --no-restore` (0 avisos, 0 erros), `dotnet test src/NttBank.Api.slnx --no-build` (4 de 4), `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` (sem diferença).
- [x] 1.4 `[Skill: create-entity]` Criar a entidade. Inputs: `Name=Customer`; `Aggregate=Customers`; `Identity=int` (gerado pelo banco; sem `Id` no `Create`). Estado, todo fixo no nascimento (`get`-only): `Name` string, `Email` (VO `Email`), `City` string, `State` string, `JoinDate` `DateOnly`, `CreatedAt` `DateTimeOffset`, `Gender` (enum `Gender`), `Status` (enum `CustomerStatus`). `Create(name, email, city, state, joinDate, gender, createdAt)` retorna `Result<Customer>`; `createdAt` entra por parâmetro (CONV-060); `Status` nasce `Inactive`. Invariante: `Name` com trim aplicado antes de validar; vazio após o trim ou acima de 256 caracteres: erro `Customer.NameInvalid` (campo `private static readonly Error` na entidade). Nenhuma outra invariante (city, state, gender e joinDate sem validação). Arquivo: `src/main/Domain/Customers/Customer.cs`. Verificação: harness da skill (build e format do Domain).
  - Relatório de conformidade (create-entity):
    - Arquivo criado: `src/main/Domain/Customers/Customer.cs` (namespace `NttBankApi.Domain.Customers`). Nenhum sobrescrito.
    - Harness: `sealed class`, construtor privado, `Create` retorna `Result<Customer>`, `Id` `int` não inicializado, propriedades `get`-only, `Error` `private static readonly` `Customer.NameInvalid`, instante por parâmetro, sem EF e sem comportamento.
    - Fora do template: trim do nome antes de validar (spec "Nome do customer é sanitizado e validado"); `Status` não é parâmetro do `Create` e nasce `Inactive` (spec "Estado inicial do customer"), passado ao construtor como as demais propriedades; enums como tipos da entidade (design, desvios).
    - Comandos: build e format do Domain; build, test (4 de 4) e format da solution: sem erro.
- [x] 1.5 `[Skill: write-dotnet-tests]` Testes do `Customer`, cobrindo CA-08, CA-09, CA-10, CA-11 e CA-16. Classe alvo: `src/main/Domain/Customers/Customer.cs`. Projeto de testes: `src/tests/UnitTests`. Arquivo de destino: `src/tests/UnitTests/Domain/Customers/CustomerTests.cs`. Dados sintéticos; instante literal `2026-01-15T10:30:00+00:00` (sem `DateTime.Now`). Critérios: CA-08 (`"  Ana Teste  "` vira `"Ana Teste"`), CA-09 (`"   "` falha `Customer.NameInvalid`), CA-10 (257 caracteres falha `Customer.NameInvalid`), CA-11 (256 caracteres tem sucesso), CA-16 (dados preservados, `CreatedAt` igual ao instante recebido, `Status` `Inactive`). Verificação: `dotnet test src/NttBank.Api.slnx` com os testes verdes.
  - Relatório de conformidade (write-dotnet-tests):
    - Arquivo criado: `src/tests/UnitTests/Domain/Customers/CustomerTests.cs`. Nenhum outro alterado. Autorização: prévia, pela aprovação da change.
    - Harness: CA-08, CA-09, CA-10, CA-11 e CA-16 com um teste cada, AAA, sem lógica, sem mocks (VO `Email` real), falha por tipo e `Code`, dados sintéticos, instante literal.
    - Fora do template: namespace pelo RootNamespace e pasta (CONV-013); comentário citando o CA (CONST-003); campos estáticos para os dados sintéticos; instante com `DateTimeOffset.Parse` do literal da task.
    - Comandos: `dotnet build src/NttBank.Api.slnx --no-restore` (0 avisos, 0 erros), `dotnet test src/NttBank.Api.slnx --no-build` (9 de 9), `dotnet format ... --verify-no-changes --no-restore` (sem diferença).

## 2. Application e repositório

- [x] 2.1 `[Skill: create-efcore-repository]` Criar porta e implementação. Inputs: `Aggregate=Customer`; `AggregateFolder=Customers`; `Operations=GetById`; `IdType=int`. Arquivos: `src/main/Application/Abstractions/Repositories/Customers/ICustomerRepository.cs` e `src/main/Infrastructure/Repositories/Customers/CustomerRepository.cs`. Só `GetByIdAsync`. Pré-condição já atendida: `DefaultDbContext` existe e é o único. Verificação: harness da skill (build e format de Application e Infrastructure; grep de infra na porta vazio).
  - Relatório de conformidade (create-efcore-repository):
    - Arquivos criados: `src/main/Application/Abstractions/Repositories/Customers/ICustomerRepository.cs` e `src/main/Infrastructure/Repositories/Customers/CustomerRepository.cs`. Nenhum sobrescrito.
    - Harness: só `GetByIdAsync`, porta sem tipo de infra (grep vazio), implementação `sealed` sobre `IEfCoreRepository<Customer, DefaultDbContext>`, retorno `Customer?`.
    - Fora do template: nenhum.
    - Comandos: build e format de Application e Infrastructure; build, test (9 de 9) e format da solution: sem erro.
- [x] 2.2 `[Skill: create-read-use-case]` Criar o use case, o mapper e os testes. Inputs: `Aggregate=Customer`; `AggregateFolder=Customers`; `Operation=GetCustomerById` (padrão GetById); `Request`: `Id` (`int`); campos do `CustomerResponse`, já desempacotados: `Id` (int), `Name` (string), `Email` (string, vindo do valor do VO), `City` (string), `State` (string), `JoinDate` (`DateOnly`), `CreatedAt` (`DateTimeOffset`), `Gender` (`Gender`), `Status` (`CustomerStatus`). `DomainErrors.CustomerError.NotFound` já existe: reutilizar. Testes de unidade cobrem CA-01 (todos os campos mapeados, para `Inactive`, exceto o valor do `id`, ver design; o CA-02 é coberto só em 4.1, decisão do responsável no apply), CA-03 (porta retorna `null`: `ResultType.NotFound` com o `Code` `Customer.NotFound`) e CA-04 (ids `0` e `-1` chegam à porta e resultam em `NotFound`); cada teste cita o CA. Arquivos: `src/main/Application/Features/Customers/GetCustomerById/` e `src/main/Application/Features/Customers/Common/` (response e mapper), testes em `src/tests/UnitTests/Application/Features/Customers/GetCustomerById/`. Avisos esperados da skill: registro de DI não feito (ver 3.3). Verificação: harness da skill (build, format, testes verdes, grep de infra e transporte vazio).
  - Relatório de conformidade (create-read-use-case):
    - Slice em `src/main/Application/Features/Customers/GetCustomerById/`: `GetCustomerByIdRequest.cs`, `GetCustomerByIdResponse.cs`, `IGetCustomerByIdUseCase.cs`, `GetCustomerByIdUseCase.cs`, `GetCustomerByIdMapper.cs`.
    - Common: `Features/Customers/Common/Models/CustomerResponse.cs` e `Common/Mappers/CustomerResponseMapper.cs`. Teste: `src/tests/UnitTests/Application/Features/Customers/GetCustomerById/GetCustomerByIdUseCaseTests.cs`. Nenhum sobrescrito.
    - Reaproveitados: `IBaseRequest`, `IUseCase`, `IResponse`, `DataResponse`, `DomainErrors.CustomerError.NotFound`.
    - Harness: porta injetada, `IMapper` real com os dois `IRegister` e `Compile()`, CA-01, CA-03, CA-04 e `request` nulo; grep de infra e transporte na Application vazio. Aviso: DI não registrado (task 3.3).
    - Fora do template: Bloco A.2 não criado (design, desvios; decisão do responsável); alias `using Result = JacksonVeroneze.NET.Result;` para o `Result.Result<T>` da skill compilar (sem `global using`); sufixo `Async` nos testes (VSTHRD200); teste de config com `RequireExplicitMapping` e `RequireDestinationMemberSource` (cenário "compila sem membro não mapeado"); CA-02 só em 4.1 (decisão do responsável).
    - Comandos: build da solution (0 avisos, 0 erros), test (14 de 14), format `--verify-no-changes` (sem diferença).

## 3. Infraestrutura e ligações

- [x] 3.1 `[Manual]` Mapeamento EF e schema do `DbContext`: criar `src/main/Infrastructure/Context/Configurations/CustomerConfiguration.cs` e aplicá-la, de forma explícita, em `DefaultDbContext.OnModelCreating`. Mapeamento conforme `design.md`, decisão 7 (tabela `customers`, schema `bank`, `id` identity, `name` até 256, `email` até 100 com conversor de valor, enums como texto). Justificativa: mapeamento EF está na lista fechada. Base: CONV-024, CONV-042, CONV-084. Verificação: build e format sem diferença, mais uma checagem descartável (não versionada) que cria `DefaultDbContext` com uma connection string fictícia, lê `Model` e confirma tabela, schema, colunas e conversões, sem abrir conexão. Não executar migration.
  - Registro `[Manual]`: criado `Infrastructure/Context/Configurations/CustomerConfiguration.cs`; `DefaultDbContext.OnModelCreating` aplica a configuração. E-mail com conversor de valor (design, decisão 7 atualizada).
    - Checagem descartável (fora do repositório, connection string fictícia, sem conexão): `bank.customers`; `id` identity; `name` varchar(256) e `email` varchar(100); `gender` e `status` como texto; todas obrigatórias. Nenhuma migration executada. Leitura de linha real não verificada.
    - Comandos: build (0 avisos, 0 erros), test (14 de 14), format `--verify-no-changes` (sem diferença).
- [x] 3.2 `[Manual]` Policy de autorização: acrescentar `AuthorizationScopes.CustomersRead = "customers.read"` e `AuthorizationPolicies.CustomersRead = "CustomersRead"` e registrar a policy em `AddAppAuthorization`, com a asserção de scope das policies existentes. Justificativa: policy de autorização está na lista fechada. Base: CONST-005, CONV-079. Verificação: build e format sem diferença; o comportamento (401 e 403) é provado em 4.1 (CA-06 e CA-07).
  - Registro `[Manual]`: `AuthorizationScopes.CustomersRead`, `AuthorizationPolicies.CustomersRead` e a policy em `AddAppAuthorization` com `AddJwtScopeRequirements`. Build (0 avisos, 0 erros), test (14 de 14), format sem diferença. 401 e 403 serão provados em 4.1.
- [x] 3.3 `[Manual]` DI e ligações: em `AddApplicationServices` (região `Feature`), registrar `ICustomerRepository` para `CustomerRepository` e `IGetCustomerByIdUseCase` para `GetCustomerByIdUseCase`, `Scoped`. `IRegister` já descobertos por `AddMapper`; sem Validator. Justificativa: DI está na lista fechada. Base: CONV-041/042/043. Verificação: build e format sem diferença; o teste de endpoint 4.1 resolve o use case registrado no host.
  - Registro `[Manual]`: `ICustomerRepository` e `IGetCustomerByIdUseCase` `Scoped` na região `Feature` de `AddApplicationServices`. Sem Validator; `IRegister` pelo `Scan` existente. Build (0 avisos, 0 erros), test (14 de 14), format sem diferença. O teste de 4.1 substitui o use case, então a resolução foi confirmada por checagem descartável (fora do repositório, connection string fictícia): `IGetCustomerByIdUseCase` resolvido com validação de escopo e `TypeAdapterConfig` global compilado.

## 4. Api

- [x] 4.1 `[Skill: create-endpoint]` Criar o endpoint e os testes. Inputs: use case `GetCustomerById`; `Aggregate=Customer`; `AggregateFolder=Customers`; `resource=customers`; `IdType=int` e `IdRouteConstraint=int` (lidos do `Request`). A skill acrescenta `RouteNames.GetCustomerById`, cria `RouteMappings` de customers e a chamada `app.AddCustomersEndpoints()` no `Program.cs`. Rota `GET /v1/customers/{id:int}` com `RequireAuthorization(AuthorizationPolicies.CustomersRead)`. Testes em `src/tests/ApiTests/Endpoints/Customers/v1/GetCustomerByIdEndpointTests.cs` (use case mockado, token com scope `customers.read` pela `ApiWebApplicationFactory`): CA-01 e CA-02 (200, envelope `data`, `createdAt` com `+00:00`, enums como texto), CA-03 (404 `ProblemDetails`, `errors` `{"general": [...]}`, corpo sem `Customer.NotFound`), CA-04 (ids `0` e `-1` chegam ao use case e dão 404), CA-05 (`abc` e `2147483648`: 404 e use case não chamado), CA-06 (sem credencial: 401), CA-07 (scope diferente: 403; use case não chamado). Verificação: harness da skill (build, format, testes verdes, grep de `DbContext`, `catch (` e `Results.NotFound(` vazio). Aviso esperado: o DI já foi feito em 3.3.
  - Relatório de conformidade (create-endpoint):
    - Criados: `Api/Endpoints/Customers/v1/GetCustomerByIdEndpoint.cs` (`IdType=int`, constraint `int`), `Api/Endpoints/Customers/v1/RouteMappings.cs`, `tests/ApiTests/Endpoints/Customers/v1/GetCustomerByIdEndpointTests.cs`. Nenhum sobrescrito.
    - Acréscimos: `RouteNames.GetCustomerById`; `app.AddCustomersEndpoints()` e o `using` em `Program.cs`. Reaproveitados: `ResultTranslator`, `RouteGroupBuilderFactory`, `AddDefaultResponseEndpoints`, `LocationBuilder`.
    - Harness: build e format da Api e da solution sem erro; CA-01 a CA-07 e nome da rota (10 testes de endpoint); grep de `DbContext`, `IRepository`, `catch (`, `Value!`, `Results.NotFound(` e `Results.BadRequest(` vazio. O CA-03 confirmou a chave `general`. DI feito em 3.3.
    - Fora do template: `AuthorizationPolicies` vem de `NttBankApi.Infrastructure.Security`; sem `using` de `RouteNames` (namespace pai); `Program.cs` chama após `UseAuthorization`; nos testes, use case mockado via `WithWebHostBuilder` sobre a `ApiWebApplicationFactory` (não editada) e `StringComparer.Ordinal` (MA0002).
    - Observação: o teste de endpoint substitui o use case, portanto não resolve o registro real de DI de 3.3. `AddDefaultResponseEndpoints` (preexistente) não documenta 400.

## 5. Integração

- [x] 5.1 Rodar, a partir da raiz, e registrar a saída: `dotnet restore src/NttBank.Api.slnx`, `dotnet build src/NttBank.Api.slnx --no-restore`, `dotnet test src/NttBank.Api.slnx --no-build`, `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore`. Verificação: os quatro verdes, todos os testes dos CA-01 a CA-16 passando, nenhum aviso novo (CONST-009).
  - Saída (a partir da raiz):
    - `dotnet restore src/NttBank.Api.slnx`: projetos atualizados, exit 0.
    - `dotnet build src/NttBank.Api.slnx --no-restore --no-incremental` (`--no-incremental` para exibir todos os avisos): 0 avisos, 0 erros.
    - `dotnet test src/NttBank.Api.slnx --no-build`: UnitTests 14 de 14, ApiTests 10 de 10; CA-01 a CA-16 citados nos testes.
    - `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore`: sem diferença.
- [x] 5.2 Conferir `git status`: só os arquivos previstos nestas tasks mudaram (nenhum `.env`, arquivo de configuração de produção ou segredo) e rodar `openspec validate get-customer-by-id --strict`. Verificação: lista de arquivos igual à prevista; validação sem erro.
  - `git status`: 7 arquivos existentes alterados (os listados em `proposal.md`, Impact), código e testes novos previstos nas tasks e a pasta da change. Nenhum `.env`, configuração ou segredo.
  - `openspec validate get-customer-by-id --strict`: válida.

## Cobertura dos CAs (CONST-003)

| CA | Task de teste |
|---|---|
| CA-01 | 2.2 (mapeamento), 4.1 (HTTP) |
| CA-02 | 4.1 (HTTP) |
| CA-03, CA-04 | 2.2 (use case), 4.1 (HTTP) |
| CA-05, CA-06, CA-07 | 4.1 |
| CA-08, CA-09, CA-10, CA-11, CA-16 | 1.5 |
| CA-12, CA-13, CA-14, CA-15 | 1.3 |

## Workflow follow-up

- Revisão humana e aprovação de proposal, specs, design e tasks antes do apply (CONST-010).
- Migration e prova contra PostgreSQL real em change própria.
- Verify e archive depois do PR aprovado por humano (CONST-008).
