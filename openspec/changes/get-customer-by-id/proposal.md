# Proposal

## Why

A API REST do NTT Bank ainda não expõe nenhum dado de customers. Esta change entrega a primeira consulta, somente leitura: obter um customer pelo id.

## What Changes

- Novo endpoint `GET /v1/customers/{id}`, protegido por JWT e pelo scope `customers.read`.
- Base técnica de customers, criada aqui porque nada existe: entidade, value object de e-mail, enums de gênero e status, porta e repositório (somente `GetById`), use case de leitura, mapeamento EF e policy de autorização.
- Sem escrita: nenhum endpoint ou use case cria, altera ou remove customer.

## Capabilities

### New Capabilities
- `customers`: consulta de um customer pelo id (contrato HTTP, regras dos dados, autorização e erros).

### Modified Capabilities
Nenhuma (`openspec/specs/` está vazio).

## Fora de escopo

- Listagem paginada (outra change) e qualquer escrita.
- Migration do banco (change própria).
- Base legal, retenção de dados e feature flag (decisão do responsável; CONST-004 e CONST-006).

## Pré-requisitos de ambiente

- Baseline verificada em `feat/get-customer-by-id` (sem diferença de código em relação à `main`): build, format e teste passam (0 testes existentes).
- Pacotes já presentes nos projetos de teste: xUnit, Moq, Shouldly e `Microsoft.AspNetCore.Mvc.Testing`. Nenhum pacote novo (CONV-087).
- Connection string (`Database:ConnectionString`) e emissor e audience JWT por configuração, sem segredo no repositório (CONV-055). Os testes não precisam de banco: mockam o use case e a porta.

## Prova ponta a ponta

- Testes de unidade do Domain e da Application e testes de endpoint com o use case mockado cobrem todos os CAs.
- A prova contra PostgreSQL real (tabela `bank.customers`, enums como texto, seed) depende da migration, que está fora desta change; fica pendente até lá.

## Impact

- Código novo em Domain, Application, Infrastructure, Api e nos dois projetos de teste.
- Alterações em arquivos existentes: `DefaultDbContext`, `AuthorizationPolicies`, `AuthorizationScopes`, `AuthorizationExtensions`, `AppServicesExtensions`, `RouteNames`, `Program.cs`.
- Segurança: toda rota exige autenticação e o scope de leitura (CONST-005).
- Dado pessoal: o e-mail é lido e devolvido, nunca logado (CONST-004).
