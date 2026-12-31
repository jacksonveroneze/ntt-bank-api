- source_plan: `_bmad-output/plan-get-customer-cards.md`
  summary: As rotas de leitura não restringem o acesso por cliente (CONV-056); quem tem `cards.read` lê os cartões de qualquer cliente, com `card_id` inteiro.
  evidence: `GetCardsPagedUseCase` só verifica se o cliente existe, e o código não liga o token a um cliente; o mesmo vale para as rotas de accounts.
- source_plan: `_bmad-output/plan-align-customers-schema.md`
  summary: Um `email` vazio em `bank_schema.customers` derruba a consulta por id e a página da listagem que o contém (medium, não verificado).
  evidence: `CustomerConfiguration.ToEmail` lança quando `Email.Create` rejeita o valor; `select count(*) from bank_schema.customers where trim(email) = ''` diz se o caso existe.
- source_plan: `_bmad-output/plan-align-accounts-schema.md`
  summary: Testes de API falham de forma intermitente porque `AddMapper` altera o `TypeAdapterConfig.GlobalSettings` compartilhado entre hosts paralelos.
  evidence: "`TypeAdapter.Adapt was already called` em `MapperExtensions.AddMapper`; reproduzido em repetições no commit base `df40fe5`, portanto anterior a esta mudança."
- source_plan: `_bmad-output/plan-align-cards-schema.md`
  summary: A falta de restrição por cliente (CONV-056) na consulta de cartões agora expõe também limite de crédito e status a quem tem `cards.read` (high).
  evidence: "`GetCardsPagedUseCase` só verifica se o cliente existe, e `CardResponse` passou a ter `CreditLimit` e `Status`; a restrição ficou fora do plano."
- source_plan: `_bmad-output/plan-align-cards-schema.md`
  summary: Os ApiTests continuam falhando de forma intermitente, então "testes verdes" (CA-06, CONST-009) não se garante em uma execução (medium).
  evidence: O commit base `a556c5f` falhou em 4 de 16 execuções; a branch, em 2 de 6. Causa provável é o `AddMapper` já registrado acima, não reconfirmada nesta mudança.
- source_plan: `_bmad-output/plan-get-customer-accounts.md`
  summary: Os ApiTests seguem falhando de forma intermitente, o que impede garantir "testes verdes" em uma execução (medium).
  evidence: 2 falhas em 7 execuções nesta mudança, ambas em `GetCustomersPagedEndpointTests`, que o diff não altera; causa provável é o `AddMapper` já registrado, não reconfirmada.
- source_plan: `_bmad-output/plan-get-card-transactions.md`
  summary: Os ApiTests seguem falhando de forma intermitente, então "testes verdes" (CA-11, CONST-009) não se garante em uma execução (medium).
  evidence: "`TypeAdapter.Adapt was already called`; o commit base `ac828c0` falhou em 5 de 10 execuções, e a mudança com `TypeAdapterConfig` próprio por host, testada fora do repositório, passou em 15 de 15."
- source_plan: `_bmad-output/plan-get-branch-by-id.md`
  summary: Os ApiTests seguem falhando de forma intermitente, então "testes verdes" (CA-07, CONST-009) não se garante em uma execução (medium).
  evidence: Em 10 execuções, o commit base `bf060be` falhou em 8 e a branch em 6, sem falha em testes de Branches. As mensagens incluem `TypeAdapter.Adapt was already called`, status HTTP inesperado e JSON inválido; a causa provável é o `AddMapper` já registrado, fora desta mudança por decisão do plano.
