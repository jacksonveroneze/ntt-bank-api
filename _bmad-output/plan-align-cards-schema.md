---
title: 'Alinhar cards à tabela bank_schema.cards'
type: bugfix
ticket: ''
created: '2026-12-31'
status: built
baseline_revision: 'a556c5f730530e988404e23f17abc1843a0c0ed8'
route: full
route_source: auto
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

**Problem:** o modelo de `Card` não corresponde à tabela real (schema, tipo das chaves, colunas, tipos e tamanhos).

**Approach:** ajustar entidade, mapeamento, filtro, repositório, use case e response à tabela. O DDL é a fonte da verdade. Sinal de sucesso: um teste do modelo EF confere coluna a coluna e a suíte passa.

## Diferenças

| Coluna | Banco | Código hoje | Ajuste |
|---|---|---|---|
| schema | `bank_schema` | `bank` (padrão do contexto) | `ToTable("cards", "bank_schema")` |
| `card_id` | integer, PK | `string`, máx. 20 | `int`, `ValueGeneratedNever` |
| `customer_id` | integer null | não existe | `int? CustomerId` |
| `account_id` | integer null | `string?`, máx. 20 | `int?` |
| `card_type` | varchar(30) | máx. 20 | 30 |
| `issue_date` | date | não existe | `DateOnly? IssueDate` |
| `expiry_date` | date | coluna `expiration_date`, timestamp com conversão | `DateOnly? ExpiryDate`, sem conversão |
| `credit_limit` | numeric(12,2) | não existe | `decimal? CreditLimit` |
| `status` | varchar(20) | não existe | `string? Status` |

## Decisões

**Confirmada pelo usuário em 2026-12-31:** os cartões de um cliente são selecionados por `cards.customer_id`, não mais pelas contas. Cartão com conta do cliente e `customer_id` nulo deixa de aparecer. Para medir no banco a divergência entre os dois critérios (informativo, não bloqueia):

```sql
select count(*) from bank_schema.cards c
left join bank_schema.accounts a using (account_id)
where c.customer_id is distinct from a.customer_id;
```

**Propostas, seguindo o ajuste de accounts:** response com todas as colunas; `expirationDate` vira `expiryDate`; `creditLimit` é `decimal?`, sem `Money`; `status` e `cardType` são texto livre.

</frozen-after-approval>

## Code Map

Caminhos sob `src/main/`.

- `Domain/Accounts/Account.cs`, `Infrastructure/Context/Configurations/AccountConfiguration.cs` -- modelo já alinhado, a copiar.
- `Infrastructure/Extensions/DatabaseExtensions.cs` -- snake case gera os nomes das colunas; não alterar.
- `Domain/Cards/`, `Application/Features/Cards/`, `Infrastructure/{Repositories/Cards,Builders/Filters}` -- alvo.
- `tests/UnitTests/Infrastructure/Context/AccountMappingTests.cs` (sob `src/`) -- modelo do teste de mapeamento.

## Tasks

Todas `[Manual]` (ajuste de arquivo existente). Testes primeiro. Caminhos sob `src/`.

- [x] `tests/UnitTests/Infrastructure/Context/CardMappingTests.cs` (novo) -- schema, tabela, chave, colunas, tipos, tamanhos, precisão e nulos (CA-01).
- [x] `tests/ApiTests/Endpoints/Customers/v1/GetCardsPagedEndpointTests.cs` -- ids `int`, campos novos, ordem numérica (CA-02 a CA-05).
- [x] `main/Domain/Cards/Card.cs` -- 8 propriedades, construtor e `Create`.
- [x] `main/Infrastructure/Context/Configurations/CardConfiguration.cs` -- conforme a tabela; remover a conversão de fuso.
- [x] `main/Application/Features/Cards/Common/Models/CardResponse.cs` e `Mappers/CardResponseMapper.cs` -- `id`, `customerId`, `accountId`, `cardType`, `issueDate`, `expiryDate`, `creditLimit`, `status`.
- [x] `main/Infrastructure/Repositories/Cards/CardRepository.cs` -- ordenação por `int`.
- [x] `CardPagedFilter`, `CardPagedFilterBuilder` -- `int CustomerId` no lugar de `AccountIds`, sempre aplicado.
- [x] `GetCardsPagedUseCase`, `GetCardsPagedMapper` -- o use case continua devolvendo 404 para cliente inexistente, perde `IAccountRepository` e preenche o filtro com `CustomerId`.
- [x] `IAccountRepository`, `AccountRepository` -- remover `GetIdsByCustomerIdAsync`, sem outro uso no código.

Sem mudança: endpoint, rota, request, validator, mapper REST, policy e DI.

## Acceptance Criteria

- CA-01: o modelo EF corresponde coluna a coluna à tabela.
- CA-02: a listagem devolve os 8 campos, ordenada por id numérico.
- CA-03: só aparecem cartões com o `customer_id` do cliente; os de outro cliente ou sem `customer_id` ficam de fora.
- CA-04: campo nulo é omitido da resposta.
- CA-05: paginação, 400, 401, 403 e 404 mantêm o comportamento.
- CA-06: build sem avisos, testes verdes, format sem diferença.

## Boundaries

Fora: migration, FK ou navegação no EF, escrita de cartões, filtros novos, schema padrão do contexto, restrição por cliente, pacote novo, acesso ao banco real.

## Impacto

- Contrato muda: `id` e `accountId` viram número, `expirationDate` vira `expiryDate` (só data), entram `customerId`, `issueDate`, `creditLimit` e `status`. Consumidores precisam ajustar.
- A rota passa a expor limite de crédito, e quem tem `cards.read` lê os cartões de qualquer cliente (CONV-056, já em `deferred-work.md`).

## Verification

- `dotnet restore src/NttBank.Api.slnx`
- `dotnet build src/NttBank.Api.slnx --no-restore`
- `dotnet test src/NttBank.Api.slnx --no-build`
- `dotnet format src/NttBank.Api.slnx --verify-no-changes --no-restore`

## Implementation Notes

- Implementado nesta sessão, sem subagente; subagente autorizado pelo usuário só para a revisão.
- `CardRepository` não precisou mudar: a ordenação segue o tipo de `Card.Id`.
- Build sem avisos e format sem diferença. UnitTests 12/12. ApiTests verdes em 4 de 6 execuções e um teste falhando (500) nas outras 2, cada vez um diferente.
- A intermitência é anterior: o commit base falhou em 4 de 16 execuções (ver `deferred-work.md`, `AddMapper`).

## Plan Change Log

## Review Triage Log

- Passagem 1 (quick): high 1, medium 1, low 1, false 0, maybe-false 0.

| Achado | Veredito | Rota | Evidência |
|---|---|---|---|
| Testes intermitentes: CA-06 e CONST-009 não se sustentam em toda execução | medium | defer | O commit base falhou em 4 de 16 execuções, portanto é anterior. |
| Teste de mapeamento não confere `ValueGeneratedNever` em `card_id` | low | patch | Asserção adicionada em `CardMappingTests`. A mesma lacuna em `AccountMappingTests` está fora deste diff. |
| `creditLimit` e `status` ampliam a exposição da falha de CONV-056 | high | defer | Confirmado no use case; a restrição por cliente foi excluída no plano aprovado. |
