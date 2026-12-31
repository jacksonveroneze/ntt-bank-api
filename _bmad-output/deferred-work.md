- source_plan: `_bmad-output/plan-get-customer-cards.md`
  summary: As rotas de leitura não restringem o acesso por cliente (CONV-056); quem tem `cards.read` lê os cartões de qualquer cliente, com `card_id` inteiro.
  evidence: `GetCardsPagedUseCase` só verifica se o cliente existe, e o código não liga o token a um cliente; o mesmo vale para as rotas de accounts.
- source_plan: `_bmad-output/plan-align-customers-schema.md`
  summary: Um `email` vazio em `bank_schema.customers` derruba a consulta por id e a página da listagem que o contém (medium, não verificado).
  evidence: `CustomerConfiguration.ToEmail` lança quando `Email.Create` rejeita o valor; `select count(*) from bank_schema.customers where trim(email) = ''` diz se o caso existe.
- source_plan: `_bmad-output/plan-align-accounts-schema.md`
  summary: Testes de API falham de forma intermitente porque `AddMapper` altera o `TypeAdapterConfig.GlobalSettings` compartilhado entre hosts paralelos.
  evidence: "`TypeAdapter.Adapt was already called` em `MapperExtensions.AddMapper`; reproduzido em repetições no commit base `df40fe5`, portanto anterior a esta mudança."
