---
title: 'Consultar transações de uma conta (GET /v1/accounts/{accountId}/transactions)'
type: feature
ticket: ''
created: '2026-12-31'
status: built
baseline_revision: '3df768998f253c2d524a423c8532045d574ac708'
route: full
route_source: pinned
risk: high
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

**Problem:** A API não permite consultar as transações de uma conta; não existe entidade, mapeamento nem response de transação.

**Approach:** Rota de leitura `GET /v1/accounts/{accountId}/transactions`, com filtros opcionais `from` e `to`, sobre `bank_schema.transactions`. O DDL é a fonte da verdade. Sinal de sucesso: a rota devolve só as transações da conta, no período pedido, coberta por testes, com a suíte verde.

## Boundaries & Constraints

**Always:** colunas do DDL: `transaction_id` bigint chave; `account_id` integer, `txn_date` date, `txn_type` varchar(30), `amount` numeric(12,2), `channel` varchar(30), `merchant_category` varchar(30), todas anuláveis; `from` e `to` são datas sem hora; campo vazio é omitido; paginação por `page` e `pageSize` (padrão 1 e 20, máximo 100), resposta `data` + `pagination`; ordem fixa por `txnDate` decrescente, sem parâmetro de ordenação; `from` e `to` opcionais e inclusivos; scope novo `transactions.read`, policy `TransactionsRead` (CONV-079), sem restrição por cliente (CONV-056 segue adiada); dado sintético nos testes (CONST-004); nada de transação em log (CONV-054).

**Never:** criar, editar ou remover transações; migration ou índice; FK ou navegação no EF; pacote novo; mudar as rotas, entidades ou mapeamentos existentes; acesso ao banco real; cliente Refit (os atributos `AliasAs` e `Query` são do consumidor).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-01 | Conta com transações | sem filtro | 200; `data` com `id`, `accountId`, `txnDate`, `txnType`, `amount`, `channel`, `merchantCategory` e `pagination`; mais recentes primeiro, empate por `id` decrescente, sem data por último | — |
| CA-02 | Isolamento | transações de outra conta ou sem `account_id` | não aparecem | — |
| CA-03 | Sem transações | conta sem transação, ou nenhuma no período | 200; `data` vazio | — |
| CA-04 | Filtro de período | `from`, `to` ou ambos | só as do período, limites incluídos; transação sem data fica de fora | — |
| CA-05 | Data inválida | `from=31/13/2026` | 400; repositórios não são chamados | padrão ASP.NET Core |
| CA-06 | Conta inexistente ou id não numérico | `9`, `abc` | 404 | `Account.NotFound` para id numérico |
| CA-07 | Campos vazios | transação só com `transaction_id` e `account_id` | resposta com `id` e `accountId` | — |
| CA-08 | Paginação | `page`, `pageSize` | a página pedida, com o total do filtro aplicado | — |
| CA-09 | Entrada inválida | `pageSize` > 100, `page=-1`, `from` maior que `to` | 400; repositórios não são chamados | ProblemDetails de validação |
| CA-10 | Acesso | sem token; token sem `transactions.read` | 401; 403 | padrão ASP.NET Core |

</frozen-after-approval>

## Code Map

Caminhos sob `src/main/`, salvo indicação.

- `Domain/Cards/Card.cs` -- modelo de entidade (`Create` recebe o `id`).
- `Infrastructure/Context/Configurations/CardConfiguration.cs` e `DefaultDbContext.cs` -- modelo do mapeamento (`bank_schema`, snake case) e registro.
- `Application/Features/Cards/` -- modelo de request, filter, response, mappers, validator e use case paginados.
- `Application/Abstractions/Repositories/Accounts/IAccountRepository.cs` -- `GetByIdAsync` já existe e checa a conta.
- `Infrastructure/Repositories/Cards/CardRepository.cs`, `Builders/Filters/CardPagedFilterBuilder.cs`, `Builders/FilterBuilder.cs` -- modelo de repositório e filtro.
- `Domain/Errors/DomainErrors.cs` -- `AccountError.NotFound` já existe.
- `Api/Endpoints/Accounts/v1/RouteMappings.cs` -- grupo `accounts`; só tem `AddGetById`.
- `Api/Endpoints/Customers/v1/GetCardsPagedEndpoint.cs` e `Models/` -- modelo de rota aninhada e mapper REST.
- `Api/Program.cs` -- `AddMapper` recebe o mapper REST novo.
- `Infrastructure/Security/`, `Extensions/{Authorization,AppServices}Extensions.cs` -- policy e DI explícito.
- `src/tests/ApiTests/Endpoints/Customers/v1/GetAccountsPagedEndpointTests.cs` -- modelo: só `IEfCoreRepository` trocado por listas.
- `src/tests/UnitTests/Infrastructure/Context/CardMappingTests.cs` -- modelo do teste de mapeamento.

## Tasks & Acceptance

**Execution:**
- [x] `[Skill create-entity]` `Domain/Transactions/AccountTransactions.cs` -- `long Id`, `int? AccountId`, `DateOnly? TxnDate`, `string? TxnType`, `decimal? Amount`, `string? Channel`, `string? MerchantCategory`.
- [x] `[Manual]` `Infrastructure/Context/` -- `AccountTransactionsConfiguration` (tabela `transactions`, `transaction_id` sem geração, tamanhos 30, precisão 12,2) e registro no `DbContext`.
- [x] `[Skill create-efcore-repository]` porta `IAccountTransactionsRepository`, `AccountTransactionsRepository`, `AccountTransactionsPagedFilter` e builder -- `AccountId` sempre aplicado; `TxnDate >= from` e `<= to` quando informados.
- [x] `[Manual]` `Infrastructure/Repositories/Transactions/AccountTransactionsRepository.cs` -- consulta própria sobre `efRepository.DbSet`: contagem, ordem decrescente, `Skip`/`Take` e `Page<AccountTransactions>`; a lib só ordena crescente.
- [x] `[Manual]` `Application/Features/Transactions/` -- `AccountTransactionsResponse` e mapper em `Common/`; `GetTransactionsPaged/` com request, response, validator, mappers e use case (conta, depois transações).
- [x] `[Manual]` `Api/Endpoints/Accounts/v1/` -- rota `{accountId:int}/transactions`, modelos REST com `[FromQuery(Name = "from")]` e `"to"`; `RouteMappings.cs` e `Program.cs`.
- [x] `[Manual]` scope, policy e DI.
- [x] `[Manual]` `src/tests/ApiTests/Endpoints/Accounts/v1/GetTransactionsPagedEndpointTests.cs` -- CA-01 a CA-10 (CONST-003); o `DbSet` em memória precisa de um provider assíncrono de teste, sem pacote novo.
- [x] `[Manual]` `src/tests/UnitTests/Infrastructure/Context/AccountTransactionsMappingTests.cs` -- colunas, tipos e nulidade iguais ao DDL (CONV-051).

**Acceptance Criteria:**
- CA-11: The suíte shall passar, com build sem avisos e format sem diferença.

## Implementation Notes

- Implementado na própria sessão, sem subagente.
- `create-entity` (`Domain/Transactions/AccountTransactions.cs`): template seguido; sem invariantes. O `Id` é `long` recebido pelo `Create`, como em `Card`. Build e format do Domain verdes.
- `create-efcore-repository` (só `GetPaged`): porta, repositório, filtro e builder criados. Fora do template, com origem no plano: consulta própria sobre `DbSet`, ordem por data decrescente e deslocamento limitado a `int.MaxValue`. A porta não referencia tipo de infra.
- Teste: `Support/InMemoryDbSet.cs` dá ao `DbSet` em memória o provider assíncrono.
- Comandos: restore, build (0 avisos), `dotnet test` e `dotnet format --verify-no-changes` sem diferença. Com `DOTNET_hostBuilder__reloadConfigOnChange=false`, por causa do limite de inotify da máquina.
- SQL conferido com o provider Npgsql e execução interceptada, sem banco: filtros, `ORDER BY txn_date IS NOT NULL DESC, txn_date DESC, transaction_id DESC`, `LIMIT`/`OFFSET`.
- Testes: os novos passaram em todas as execuções que terminaram. Em 10 execuções da suíte, 3 tiveram uma falha em testes antigos (`TypeAdapter.Adapt was already called`) e 1 abortou com erro interno do CLR. No commit base, 3 de 10 falharam.
- Não verificado: execução contra um banco real.

## Plan Change Log

## Review Triage Log

Passo 1 (quick): high 0, medium 1, low 2, false 0, maybe-false 0.

| Achado | Veredito | Rota | Evidência |
|---|---|---|---|
| O teste de ordenação em memória não protege "sem data por último" (CA-01, CONST-003) | medium | patch | LINQ em memória já põe nulos por último em ordem decrescente. Novo `AccountTransactionsRepositoryTests` confere o `ORDER BY` do SQL gerado. |
| O caso de isolamento não enviava `accountId` na query, ao contrário do comentário | low | patch | O `InlineData` passou a usar `?accountId=9`. |
| Caso de uso, mapper e endpoint marcados `[Manual]`, havendo as skills `create-read-use-case`, `create-mapper` e `create-endpoint` (`AGENTS.md`) | low | reject | As três skills não foram carregadas. O código copia o padrão de cards, com build e testes verdes; refazê-lo não muda comportamento. Desvio de processo informado ao responsável. |

## Design Notes

- O `AccountTransactionsRepository` foge do padrão dos demais só na consulta paginada. Ordem: `OrderByDescending(TxnDate.HasValue)`, `ThenByDescending(TxnDate)`, `ThenByDescending(Id)`; o primeiro critério evita que o PostgreSQL ponha as datas nulas no topo.
- Os testes de rota usam listas em memória; a ordem no SQL é conferida por `AccountTransactionsRepositoryTests`, com a execução interceptada.
- `transactions.read` precisa ser criado no Auth0, fora do repositório.
- A entidade se chama `AccountTransactions` (decisão do responsável), e os tipos derivados seguem o nome. As pastas continuam `Transactions`: uma pasta `AccountTransactions` daria um namespace igual ao nome da classe.
- Nomes da response seguem as colunas do DDL (`txnDate`, `txnType`), como `cardType` e `accountType`; `transaction_id` sai como `id`.
- A rota fica em `Endpoints/Accounts/v1`, porque a conta é o recurso principal.
- O DDL não mostra índice em `account_id`; em tabela grande a consulta pode passar do timeout de 5 s. Fora do escopo.
- `openspec/` não existe no repositório; segue o fluxo dos planos anteriores.
- Branch: nova `feat/get-account-transactions` a partir da `main`; nenhuma das existentes trata deste assunto.
- ApiTests têm falha intermitente já registrada em `deferred-work.md`.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos, 0 erros
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
