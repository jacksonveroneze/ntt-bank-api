# Design

## Context

Estado observado na `main` (build, testes e format verdes). Escopo: `proposal.md`; requisitos e CAs: `specs/customers/spec.md`.

- Existe: `Customer`, `Gender`, `CustomerStatus`, `ICustomerRepository`/`CustomerRepository` (só `GetByIdAsync`), `CustomerResponse` e `CustomerResponseMapper`, `IUseCase`, `DataResponse<T>`, mapeamento EF, policy `CustomersRead`, scope `customers.read`, grupo `/v1/customers` (`RouteMappings`), `ApiWebApplicationFactory`.
- Não existe: tipos de paginação (`PagedRequest`, `PagedResponse`, `PageInfoResponse`, `PageInfoResponseMapper`), validator, registro de `IValidator<>`.
- `AddMapper` faz `Scan` só de Application e Infrastructure: um `IRegister` da Api precisa de registro explícito.
- `UnitTests` referencia só Application e Domain.
- `JacksonVeroneze.NET.EntityFramework` 1.4.0, `GetPagedAsync` (código-fonte da lib): ordena por uma chave, sempre crescente, e ignora `OrderBy` e direção de `PaginationParameters`. `SortDirection` está em `JacksonVeroneze.NET.Pagination.Enums` (`Ascending`, `Descending`).

### Arquivos preexistentes que nenhuma task reescreve

`IUseCase.cs`, `IResponse.cs`, `DataResponse.cs`, `CustomerResponse.cs`, `CustomerResponseMapper.cs`, `ResultTranslator.cs`, `LocationBuilder.cs`, `RouteGroupBuilderFactory.cs`, `Customer.cs`, enums, `DefaultDbContext.cs`, `CustomerConfiguration.cs`, `ApiWebApplicationFactory.cs` e os testes existentes. `ICustomerRepository.cs` e `CustomerRepository.cs` só recebem acréscimos (decisão 2).

## Goals / Non-Goals

**Goals:** entregar a listagem conforme a spec, reaproveitando o que a consulta por id criou.

**Non-Goals:** migration, índice, seed, escrita, cursor, filtros além de `gender` e `status`, teste com banco real, logging no use case (CONV-027).

## Decisions

1. **Slice.** `Application/Features/Customers/GetCustomersPaged/`, com `CustomerPagedFilter` em `Features/Customers/Common/Filters/` e o response de item já existente. Base: CONST-001, CONV-009.
2. **Repositório (decisão do responsável no propose).** Task `[Skill: create-efcore-repository]` com desvio: a skill para quando porta e implementação existem; aqui ela segue regras, template e harness, mas só acrescenta `GetPagedAsync(CustomerPagedFilter, CancellationToken)` aos dois arquivos e cria o filtro. `GetByIdAsync` e o construtor não mudam. A porta usa o filtro (contrato da create-read-use-case), não `page`/`pageSize` soltos.
3. **Consulta própria sobre `efRepository.DbSet`.** O `GetPagedAsync` da lib não faz ordem decrescente nem desempate. A implementação: `AsNoTracking`, filtro, `CountAsync`, ordenação, `Skip`/`Take`, `ToArrayAsync` e `ToPage(pagination, count)`. Alternativa descartada: usar o método da lib (não atende CA-30 a CA-33).
4. **Composição isolada (decisão do responsável no propose).** Dois métodos `internal static` em `CustomerRepository`: `ApplyFilter(IQueryable<Customer>, CustomerPagedFilter)` e `ApplyOrderAndPage(IQueryable<Customer>, PaginationParameters)`. `IQueryable` não sai pela porta (CONV-034, CONV-065). `orderBy` comparado com `OrdinalIgnoreCase`; qualquer outro valor cai em `id` (o validator já barrou). Sempre `ThenBy(Id)`. Deslocamento calculado em `long`; acima de `int.MaxValue`, a página é vazia (`page` sem teto, CA-20), evitando overflow. Guard para `filter` e `filter.Pagination` (CONV-067).
5. **Teste em memória (decisão do responsável no propose).** `UnitTests` referencia a Infrastructure e a Infrastructure declara `InternalsVisibleTo` para `UnitTests` (task [Manual], sem pacote novo). Os testes usam `AsQueryable()` sobre uma lista. Como `Id` e `Status` não são atribuíveis (`Create` fixa `Inactive`), o teste os define por reflexão no campo de apoio; o Domain não muda. Base: CONST-003.
6. **Validação.** `GetCustomersPagedValidator`, chamado pelo endpoint antes do use case; falha vira `ValidationProblem`. O binding de enum aceita número indefinido, por isso `IsInEnum` em `Gender`, `Status` e `Order`. Erro de formato é barrado no binding. Base: CONST-005, CONV-029/038.
7. **Resposta.** `RestRequest`/`RestResponse`/`RestMapper` do padrão paginado. Enums e `createdAt` saem como na consulta por id. Base: CONV-070.
8. **Ligações (task [Manual]).** `IGetCustomersPagedUseCase` e `IValidator<GetCustomersPagedRequest>` `Scoped` em `AddApplicationServices`, sem `AddFluentValidation` (scanning, CONV-042); `GetCustomersPagedRestMapper` aplicado a `TypeAdapterConfig.GlobalSettings` no `Program.cs`; `.AddGetPaged()` na cadeia do `RouteMappings` (a spec define como `[Manual]`).
9. **400 documentado (task [Manual]).** `.ProducesProblem(StatusCodes.Status400BadRequest)` em `AddDefaultResponseEndpoints`. O helper é compartilhado: a consulta por id também passa a listar 400, sem mudar comportamento. Ele segue listando 404, que a listagem nunca devolve; removê-lo está fora da exceção autorizada.
10. **Acesso.** Reuso de `AuthorizationPolicies.CustomersRead`. Base: CONST-005, CONV-079.

### Desvios deliberados do template das skills (a spec vence)

- **PagedRequest** (create-read-use-case, Bloco A.2): `Page` e `PageSize` não convertem `0` no padrão (`init` atribui o valor recebido), para `0` responder 400 (CA-21). Os cenários de teste que esperam `0` virar padrão são invertidos.
- **Validator**: `orderBy` sem diferenciar maiúsculas (`Contains` com `StringComparer.OrdinalIgnoreCase`), ajuste pedido na spec; `IsInEnum` nos três enums (CA-23).
- **Repositório**: acréscimo em arquivos existentes, assinatura com filtro, consulta própria sobre `DbSet`, métodos `internal static` (decisões 2 a 4).
- **Endpoint**: a create-endpoint não edita o `RouteMappings`; a linha é da task [Manual] 4.2, e os testes de integração vêm depois (4.3).
- **Alias** `using Result = JacksonVeroneze.NET.Result;` no use case e na interface, como no slice existente.

### Tasks dispensadas

- `create-mapper` e `write-dotnet-tests` para o use case, o validator e o endpoint: saem de `create-read-use-case` e `create-endpoint`.
- Entidade, value object, enums, mapeamento EF e policy: já existem.
- Teste do repositório com banco real: outra change (lacuna abaixo).

### O que cada skill exige que falte no repo

| Skill | Falta | Task |
|---|---|---|
| create-efcore-repository | nada (desvio da decisão 2) | 1.1 |
| write-dotnet-tests | referência e visibilidade para a Infrastructure | 1.2 |
| create-read-use-case | porta com `GetPagedAsync` | 1.1 |
| create-endpoint | use case e validator; 400 no helper | 2.1, 3.1 |
| (runtime e testes de integração) | DI, `IRegister` da Api, rota | 4.2 |

## Risks / Trade-offs

- [Lacuna: o repositório não é testado com banco real; tradução SQL, filtro de enum gravado como texto, collation da ordem por nome e `timestamptz` não são provados] → change própria, junto com a migration. A ordem por nome em memória pode diferir da do PostgreSQL.
- [Contagem e leitura são duas consultas; escrita concorrente pode divergir o total] → mesmo comportamento da lib; aceito.
- [Mapster com `RequireDestinationMemberSource` pode rejeitar o `ConstructUsing` de `PaginationParameters`] → o teste do use case compila a config com as mesmas flags; falha é bloqueio do apply.
- [`TypeAdapterConfig.GlobalSettings` é compartilhado por hosts de teste em paralelo] → os testes de API rodam na task 4.3; instabilidade é bloqueio.
- [Em Development o corpo do erro de binding difere do de produção] → só o status é contrato (CA-24).

## Premissas

- `page=` ou `pageSize=` vazios seguem o binding padrão (valor ausente, usa o padrão); a spec não os trata e não há CA.
