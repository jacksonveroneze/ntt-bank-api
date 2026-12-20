# Tasks

Regras gerais do apply (AGENTS.md e `openspec/config.yaml`): task `[Skill]` carrega a skill pela ferramenta Skill e segue template, regras e harness; depois roda `git status` e registra aqui o relatório de conformidade (arquivos, itens do harness, trechos fora do template com a origem). Antes de marcar concluída, roda build, test e format e registra os comandos. Desvios do template: `design.md`, "Desvios deliberados". Todo teste cita o CA no nome ou em comentário (CONST-003); dados sintéticos (CONST-004).

Autorização prévia para a task `write-dotnet-tests` (1.3): a aprovação desta change autoriza escrever o arquivo de destino indicado. Comando de build: `dotnet build src/NttBank.Api.slnx --no-restore`.

## 1. Repositório

- [x] 1.1 `[Skill: create-efcore-repository]` Acrescentar `GetPaged` (desvio aprovado, design decisões 2 a 4). Inputs: `Aggregate=Customer`; `AggregateFolder=Customers`; `Operations=GetPaged`; `IdType=int`. Criar `src/main/Application/Features/Customers/Common/Filters/CustomerPagedFilter.cs` (`Gender? Gender`, `CustomerStatus? Status`, `PaginationParameters? Pagination`, forma do padrão GetPaged da create-read-use-case). Acrescentar `GetPagedAsync(CustomerPagedFilter, CancellationToken)` retornando `Task<Page<Customer>>` à porta e à implementação, com os métodos `internal static` `ApplyFilter` e `ApplyOrderAndPage`. `GetByIdAsync` intacto. Verificação: harness da skill (build e format de Application e Infrastructure; porta sem tipo de infra) e diff só com acréscimos nos arquivos existentes.
  - Relatório de conformidade (create-efcore-repository):
    - Criado: `src/main/Application/Features/Customers/Common/Filters/CustomerPagedFilter.cs`. Só acréscimos (105 linhas, nenhuma removida) em `ICustomerRepository.cs` e `CustomerRepository.cs`.
    - Harness: porta sem tipo de infra (grep vazio), retorno `Page<Customer>`, construtor e `GetByIdAsync` intactos, só a operação pedida; build e format de Application e Infrastructure sem aviso.
    - Fora do template: acréscimo em arquivos existentes, assinatura com filtro, consulta própria sobre `efRepository.DbSet`, métodos `internal static` e privados de ordenação, deslocamento em `long` (design, decisões 2 a 4). Pelo analyzer MA0015, a guarda de `filter.Pagination` é `?? throw new ArgumentException(..., nameof(filter))` (CONV-067) em vez de `ThrowIfNull`.
    - Comandos: build da solution (0 avisos, 0 erros), test (14 + 10), format `--verify-no-changes` (sem diferença).
- [x] 1.2 `[Manual]` Ligação de teste: `ProjectReference` para a Infrastructure em `src/tests/UnitTests/UnitTests.csproj` e `InternalsVisibleTo` para `UnitTests` em `src/main/Infrastructure/Infrastructure.csproj`. Justificativa: item fora da lista fechada, autorizado pelo responsável no propose. Base: CONV-087 (sem pacote). Verificação: build, testes e format da solution verdes.
  - Registro `[Manual]`: `ProjectReference` da Infrastructure em `UnitTests.csproj` e `InternalsVisibleTo` para `UnitTests` em `Infrastructure.csproj`; sem pacote. Restore, build (0 avisos, 0 erros), test (14 + 10) e format sem diferença.
- [x] 1.3 `[Skill: write-dotnet-tests]` Testes da composição da consulta. Classe alvo: `src/main/Infrastructure/Repositories/Customers/CustomerRepository.cs` (`ApplyFilter`, `ApplyOrderAndPage`). Projeto de testes: `src/tests/UnitTests`. Destino: `src/tests/UnitTests/Infrastructure/Repositories/Customers/CustomerRepositoryTests.cs`. Critérios: CA-20, CA-25, CA-26, CA-27, CA-28, CA-30, CA-31, CA-32, CA-33 e CA-34, como na spec; `Id` e `Status` definidos por reflexão (design, decisão 5). Verificação: `dotnet test src/NttBank.Api.slnx` verde.
  - Relatório de conformidade (write-dotnet-tests):
    - Arquivo criado: `src/tests/UnitTests/Infrastructure/Repositories/Customers/CustomerRepositoryTests.cs`. Nenhum arquivo de produção alterado. Autorização: prévia, pela aprovação da change.
    - Harness: CA-20, CA-25 a CA-28 e CA-30 a CA-34 com teste (19 casos), AAA, sem laço nem `if`, sem mocks, dados sintéticos.
    - Fora do template: `Id` e `Status` por reflexão no campo de apoio e consulta em memória (design, decisão 5); métodos síncronos (classe alvo síncrona); alias de `SortDirection` (ambíguo com `Shouldly.SortDirection`); namespace pelo RootNamespace e pasta (CONV-013).
    - Comandos: build (0 avisos, 0 erros), test (33 + 10), format `--verify-no-changes` (sem diferença).

## 2. Application

- [x] 2.1 `[Skill: create-read-use-case]` Use case, mapper, validator e testes. Inputs: `Aggregate=Customer`; `AggregateFolder=Customers`; `Operation=GetCustomersPaged`; `Request`: filtros `Gender? Gender` e `CustomerStatus? Status`; campos ordenáveis `Id`, `Name`, `CreatedAt`; ordenação padrão `Id` `Ascending`; `MaxPageSize=100`; `CustomerResponse` existente (reutilizar); namespace `NttBankApi.Application.Features.Customers.GetCustomersPaged`; `IdType=int`. A skill cria os tipos de paginação que faltam (Bloco A.2). Aplicar os desvios de `PagedRequest` e do validator. Testes em `src/tests/UnitTests/Application/Features/Customers/GetCustomersPaged/`: use case com CA-17 (itens, paginação e filtro padrão entregue à porta), CA-18 e CA-38 (mapeamento dos campos); validator com CA-19, CA-21, CA-22, CA-23 e CA-34. Verificação: harness da skill (build, format, testes verdes, grep de infra e transporte vazio). DI fica para 4.2.
  - Relatório de conformidade (create-read-use-case):
    - Slice em `src/main/Application/Features/Customers/GetCustomersPaged/`: `GetCustomersPagedRequest.cs`, `GetCustomersPagedResponse.cs`, `GetCustomersPagedValidator.cs`, `IGetCustomersPagedUseCase.cs`, `GetCustomersPagedUseCase.cs`, `GetCustomersPagedMapper.cs`.
    - Bloco A.2: `Common/Models/Response/PageInfoResponse.cs` e `PagedResponse.cs`, `Common/Mappers/PageInfoResponseMapper.cs`, `Common/Models/Request/PagedRequest.cs`.
    - Testes: `GetCustomersPagedUseCaseTests.cs` e `GetCustomersPagedValidatorTests.cs`. Nenhum arquivo preexistente alterado.
    - Reaproveitados: `IBaseRequest`, `IUseCase`, `DataResponse`, `CustomerResponse`, `CustomerResponseMapper`, `CustomerPagedFilter` (1.1).
    - Harness: porta injetada, `IMapper` real com os três `IRegister` e `Compile()`; CA-17, CA-18, CA-19, CA-21, CA-22, CA-23, CA-34 e CA-38, `request` nulo e filtro entregue à porta; grep de infra e transporte vazio; sem `!` em produção. Aviso: DI de use case, `IRegister` e validator não foi feito (4.2).
    - Fora do template: `Page` e `PageSize` sem conversão de `0` (design, desvios; CA-21), como propriedades automáticas por exigência do analyzer S2292; `orderBy` com `OrdinalIgnoreCase` e `IsInEnum` nos três enums (design, desvios); alias `Result` (design); sufixo `Async` e alias de `SortDirection` nos testes.
    - Comandos: build (0 avisos, 0 erros), test (59 + 10), format `--verify-no-changes` (sem diferença).

## 3. Respostas padrão da Api

- [x] 3.1 `[Manual]` Acrescentar o 400 (`ProducesProblem`) em `src/main/Api/Endpoints/Extensions/RouteHandlerBuilderExtensions.cs`. Justificativa: helper da Api, na lista fechada. Base: design, decisão 9. Verificação: build, testes e format verdes; CA-37 é provado em 4.3.
  - Registro `[Manual]`: `.ProducesProblem(StatusCodes.Status400BadRequest)` em `AddDefaultResponseEndpoints` (uma linha). Build (0 avisos, 0 erros), test (59 + 10), format sem diferença. CA-37 será provado em 4.3.

## 4. Endpoint e ligações

- [ ] 4.1 `[Skill: create-endpoint]` Endpoint, modelos REST e teste do mapper. Inputs: use case `GetCustomersPaged`; `Aggregate=Customer`; `AggregateFolder=Customers`; `resource=customers`; namespace `NttBankApi.Api.Endpoints.Customers.v1`; filtros `Gender` e `Status`; ordenáveis `Id`, `Name`, `CreatedAt`; `IdType` não se aplica. Não editar `RouteMappings` nem `Program.cs` (4.2). Teste do mapper (config compila; `null` preserva os padrões, CA-17) em `src/tests/ApiTests/Endpoints/Customers/v1/Models/GetCustomersPagedRestMapperTests.cs`. Verificação: harness da skill, passos 1, 2 e 4, e o teste do mapper verde; o relatório só fecha em 4.3.
- [ ] 4.2 `[Manual]` Ligações: DI do use case e do validator em `AddApplicationServices`; `GetCustomersPagedRestMapper` em `TypeAdapterConfig.GlobalSettings` no `Program.cs`; `.AddGetPaged()` no `RouteMappings`, preservando `.AddGetById()`. Justificativa: DI e `Program.cs` estão na lista fechada; o registro da rota é `[Manual]` por definição da spec. Base: CONV-041/042/043. Verificação: build, testes e format verdes, e checagem descartável (fora do repositório, connection string fictícia, sem conexão) que resolve use case e validator com validação de escopo e compila a config do Mapster.
- [ ] 4.3 `[Skill: create-endpoint]` Testes de integração e fechamento do harness. Destino: `src/tests/ApiTests/Endpoints/Customers/v1/GetCustomersPagedEndpointTests.cs`; use case mockado, validator real, `ApiWebApplicationFactory` sem edição. Critérios: CA-17, CA-18, CA-19, CA-21, CA-22, CA-23, CA-24, CA-29, CA-34, CA-35, CA-36, CA-37 e CA-38; falha do use case traduzida pelo `ResultType` (cenário mínimo da skill). Em todo 400, 401 e 403, o use case não é chamado. Verificação: harness completo da skill (build, format, testes verdes, grep vazio).

## 5. Integração

- [ ] 5.1 Na raiz: `dotnet restore src/NttBank.Api.slnx`, `dotnet build src/NttBank.Api.slnx --no-restore --no-incremental`, `dotnet test src/NttBank.Api.slnx --no-build`, `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore`. Verificação: os quatro verdes, CA-17 a CA-38 com teste passando, nenhum aviso novo (CONST-009); registrar a saída.
- [ ] 5.2 Conferir `git status` (só os arquivos previstos; nenhum segredo) e rodar `openspec validate get-customer-paged --strict`. Verificação: lista igual à prevista e validação sem erro.

## Cobertura dos CAs (CONST-003)

| CA | Task de teste |
|---|---|
| CA-17 | 2.1, 4.1, 4.3 |
| CA-18, CA-19, CA-21, CA-22, CA-23, CA-38 | 2.1, 4.3 |
| CA-20, CA-25, CA-26, CA-27, CA-28 | 1.3 |
| CA-30, CA-31, CA-32, CA-33 | 1.3 |
| CA-34 | 1.3, 2.1, 4.3 |
| CA-24, CA-29, CA-35, CA-36, CA-37 | 4.3 |

## Workflow follow-up

- Revisão humana e aprovação de proposal, specs, design e tasks antes do apply (CONST-010).
- Antes de criar a branch: listar as existentes e perguntar se alguma deve ser reaproveitada (AGENTS.md).
- Teste do repositório com PostgreSQL real e migration em change própria.
- Verify e archive depois do PR aprovado por humano (CONST-008).
