- source_plan: `_bmad-output/plan-get-customer-cards.md`
  summary: As rotas de leitura não restringem o acesso por cliente (CONV-056); quem tem `cards.read` lê os cartões de qualquer cliente, com `card_id` inteiro.
  evidence: `GetCardsPagedUseCase` só verifica se o cliente existe, e o código não liga o token a um cliente; o mesmo vale para as rotas de accounts.
