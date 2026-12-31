---
title: 'Consultar transações de um cartão (GET /v1/cards/{cardId}/transactions)'
type: feature
ticket: ''
created: '2026-12-31'
status: built
baseline_revision: 'ac828c05d240453761498c5f0e1f4e06d3258a84'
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

**Problem:** A API não permite consultar as transações de um cartão; não há entidade, mapeamento nem response para `bank_schema.card_transactions`.

**Approach:** Rota de leitura `GET /v1/cards/{cardId}/transactions`, com `from`, `to`, `page` e `pageSize`. O DDL é a fonte da verdade. Sinal de sucesso: a rota devolve só as transações do cartão, no período pedido, coberta por testes, com a suíte verde.

## Boundaries & Constraints

**Always:** colunas do DDL: `card_txn_id` bigint chave; `card_id` integer, `txn_date` date, `merchant_category` varchar(30), `amount` numeric(12,2), `is_fraud` smallint, todas anuláveis. Mesmo contrato da rota de transações por conta: `from` e `to` opcionais, inclusivos, sem hora; `page`/`pageSize` padrão 1 e 20, máximo 100; resposta `data` + `pagination`; ordem fixa por `txnDate` decrescente; campo vazio é omitido; dado sintético nos testes (CONST-004); nada de transação em log (CONV-054). Response: `id`, `cardId`, `txnDate`, `merchantCategory`, `amount`, `isFraud`; `isFraud` sai como o número da coluna, sem conversão. Scope novo `card_transactions.read`, policy `CardTransactionsRead` (CONV-079). Sem restrição por cliente (CONV-056 segue adiada).

**Never:** criar, editar ou remover transações; migration ou índice; FK ou navegação no EF; pacote novo; mudar rotas, entidades ou mapeamentos existentes; acesso ao banco real; cliente Refit (`AliasAs` e `Query` são do consumidor).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| CA-01 | Cartão com transações | sem filtro | 200; todos os campos da response; mais recentes primeiro, empate por `id` decrescente, sem data por último | — |
| CA-02 | Isolamento | outro cartão, sem `card_id`, `?cardId=` na query | não aparecem | — |
| CA-03 | Sem transações | cartão sem transação ou nada no período | 200; `data` vazio | — |
| CA-04 | Período | `from`, `to` ou ambos | limites incluídos; sem data fica de fora | — |
| CA-05 | Data inválida | `from=abc` | 400, sem consultar o banco | padrão ASP.NET Core |
| CA-06 | Cartão inexistente ou id não numérico | `9`, `abc` | 404 | `Card.NotFound` para id numérico |
| CA-07 | Campos vazios | só chave e `card_id` | só `id` e `cardId` | — |
| CA-08 | Paginação | `page`, `pageSize` | a página pedida, total do filtro | — |
| CA-09 | Entrada inválida | `pageSize=101`, `page=-1`, `from` > `to` | 400, sem consultar o banco | ProblemDetails |
| CA-10 | Acesso | sem token; sem `card_transactions.read`, mesmo com `transactions.read` | 401; 403 | padrão ASP.NET Core |

</frozen-after-approval>

## Code Map

Caminhos sob `src/main/`, salvo indicação. Modelo a copiar: a feature de transações por conta (`plan-get-account-transactions.md`).

- `Domain/Transactions/AccountTransactions.cs` -- modelo de entidade; é outra tabela, não alterar.
- `Domain/Cards/Card.cs`, `CardConfiguration.cs` -- `Id` é `int`, compatível com `card_id`; não mudam.
- `Domain/Errors/DomainErrors.cs` -- falta `CardError.NotFound`.
- `Application/Abstractions/Repositories/Cards/ICardRepository.cs`, `Infrastructure/Repositories/Cards/CardRepository.cs` -- só têm `GetPagedAsync`; falta `GetByIdAsync` (modelo: `AccountRepository`).
- `Infrastructure/Context/DefaultDbContext.cs` -- registro explícito; snake case por convenção.
- `Infrastructure/Repositories/Transactions/AccountTransactionsRepository.cs` -- consulta própria, porque a lib só ordena crescente.
- `Application/Features/Transactions/` -- `GetTransactionsPaged/` é o da conta; o do cartão precisa de pasta própria.
- `Api/Endpoints/Accounts/v1/` -- modelo de rota, modelos REST e mapper. Não existe grupo `Endpoints/Cards`.
- `Api/Program.cs` -- `AddMapper` e mapeamento dos grupos.
- `Infrastructure/Extensions/AppServicesExtensions.cs` -- DI explícito.
- `src/tests/ApiTests/Support/InMemoryDbSet.cs` -- reutilizar.

## Tasks & Acceptance

**Execution:**
- [x] `[Skill create-entity]` `Domain/Transactions/CardTransactions.cs` -- `long Id`, `int? CardId`, `DateOnly? TxnDate`, `string? MerchantCategory`, `decimal? Amount`, `short? IsFraud`.
- [x] `[Manual]` `Infrastructure/Context/` -- `CardTransactionsConfiguration` (`card_transactions`, `card_txn_id` sem geração, tamanho 30, precisão 12,2) e registro no `DbContext`.
- [x] `[Manual]` `Domain/Errors/DomainErrors.cs`, `ICardRepository`, `CardRepository` -- `CardError.NotFound` e `GetByIdAsync`.
- [x] `[Skill create-efcore-repository]` porta `ICardTransactionsRepository`, repositório, `CardTransactionsPagedFilter` e builder -- `CardId` sempre aplicado; consulta própria com a ordem de CA-01.
- [x] `[Skill create-mapper]` `Application/Features/Transactions/` -- `CardTransactionsResponse` e mappers.
- [x] `[Skill create-read-use-case]` `Features/Transactions/GetCardTransactionsPaged/` -- request, response, validator, use case (cartão, depois transações).
- [x] `[Skill create-endpoint]` `Api/Endpoints/Cards/v1/` -- `RouteMappings`, rota `{cardId:int}/transactions`, modelos REST com `from`/`to`; `Program.cs`.
- [x] `[Manual]` `Infrastructure/Security/`, `Extensions/{Authorization,AppServices}Extensions.cs` -- scope, policy e DI.
- [x] `[Manual]` `src/tests/ApiTests/Endpoints/Cards/v1/GetCardTransactionsPagedEndpointTests.cs` -- CA-01 a CA-10 (CONST-003).
- [x] `[Manual]` `src/tests/UnitTests/` -- mapeamento coluna a coluna contra o DDL e `ORDER BY` do SQL gerado.

**Acceptance Criteria:**
- CA-11: The suíte shall passar, com build sem avisos e format sem diferença.

## Implementation Notes

- Implementado por um subagente. Skills carregadas: `create-entity`, `create-efcore-repository`, `create-mapper`, `create-read-use-case` e `create-endpoint`.
- Conformidade: os arquivos das tasks `[Skill]` seguem a feature de transações por conta. Fora dos templates, com origem no plano: consulta própria com ordem decrescente; ordem fixa (REST mapper ignora `OrderBy`/`Order`); `from`/`to` e validação `from` <= `to`; rota `{cardId:int}/transactions` e método `AddGetCardTransactionsPaged`; validação de `output.Value` por exceção. Os testes previstos pelos harnesses (use case, validator, response mapper e REST mapper) foram acrescentados após revisão.
- Restore, build (0 avisos) e `dotnet format --verify-no-changes` verdes, com `DOTNET_hostBuilder__reloadConfigOnChange=false`.
- UnitTests: 29/29. ApiTests (96): na verificação final, 1 de 3 execuções passou inteira e 2 tiveram falhas intermitentes (1 e 2). CA-11 não se garante em uma execução.
- Diagnóstico em cópia fora do repositório: o commit base falhou em 5 de 10; esta mudança com `TypeAdapterConfig` próprio por host passou em 15 de 15. A correção fica fora deste plano.
- Não verificado: execução contra banco real e scope no Auth0.

## Plan Change Log

## Review Triage Log

Passo 1 (quick): high 0, medium 2, low 0, false 0, maybe-false 0.

| Achado | Veredito | Rota | Evidência |
|---|---|---|---|
| CA-11: os ApiTests falham de forma intermitente (CONST-009) | medium | defer | `AddMapper` altera o `TypeAdapterConfig.GlobalSettings`; o commit base já falhava (5 de 10). |
| Faltam os testes de caso de uso, validator, mapper e REST mapper exigidos pelas skills (`AGENTS.md`) | medium | patch | O diff só tinha testes de rota, de mapeamento EF e de SQL. Enviado ao subagente de implementação. |

## Design Notes

- `card_transactions.read` precisa ser criado no Auth0, fora do repositório; sem isso a rota responde 403.
- Nomes `CardTransactions*` seguem `AccountTransactions` (decisão anterior do responsável). O par conta/cartão se repete sem base genérica (CONV-081).
- `transaction_id` sai como `id` na conta; aqui `card_txn_id` também.
- O DDL não mostra índice em `card_id`; tabela grande pode passar do timeout de 5 s.
- Falha intermitente conhecida nos ApiTests (`deferred-work.md`). Há um worktree `fix/mapster-config-per-host` em outra sessão; não tocar, e esperar conflito possível em `Program.cs`.
- Branch nova `feat/get-card-transactions` a partir da `main`.

## Verification

**Commands:**
- `dotnet restore src/NttBank.Api.slnx` -- expected: sucesso
- `dotnet build src/NttBank.Api.slnx --no-restore` -- expected: 0 avisos
- `dotnet test src/NttBank.Api.slnx --no-build` -- expected: tudo verde
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore` -- expected: sem diferença
