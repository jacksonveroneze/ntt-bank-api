# Proposal

## Why

A API só consulta um customer por id. Falta listar customers com paginação e filtros, em API REST somente leitura.

## What Changes

- Novo endpoint `GET /v1/customers`, com paginação, ordenação e filtros por gênero e status, restrito ao scope `customers.read`.
- `GetPaged` acrescentado ao repositório de customers existente, preservando o `GetById`.
- Tipos comuns de paginação, usados pela primeira vez.
- A documentação das respostas padrão passa a incluir o 400, também no endpoint por id (só documentação).
- O projeto `UnitTests` passa a referenciar a Infrastructure.

## Capabilities

### New Capabilities
- `customers`: listagem paginada, filtrada e ordenada de customers. A capability ainda não está em `openspec/specs/` (a change `get-customer-by-id` não foi arquivada); este delta só acrescenta requisitos.

### Modified Capabilities
Nenhuma.

## Fora de escopo

- Consulta por id (já existe) e qualquer escrita.
- Migration do banco.
- Teste do repositório com banco real (outra change).
- Base legal, retenção de dados e feature flag (decisão do responsável; CONST-004 e CONST-006).

## Pré-requisitos de ambiente

- Baseline verificada na `main`: restore, build (0 avisos), testes (14 de unidade e 10 de API) e format verdes.
- Nenhum pacote novo (CONV-087). Testes sem banco, Redis ou OTel; não usar `dotnet run`.

## Prova ponta a ponta

- Testes de integração da API com o use case mockado: contrato HTTP, validação e acesso.
- Testes de unidade do use case, do validator e da composição da consulta em memória: filtro, ordenação e recorte (CONST-003).
- A tradução da consulta para PostgreSQL fica sem prova até a change com banco real. Sem migration nem seed nesta change.

## Impact

- Código novo em Application, Api e nos dois projetos de teste.
- Alterações: `ICustomerRepository`, `CustomerRepository`, `Infrastructure.csproj`, `UnitTests.csproj`, `AppServicesExtensions`, `Program.cs`, `RouteMappings`, `RouteHandlerBuilderExtensions`.
- Dado pessoal: o e-mail é lido e devolvido, nunca logado (CONST-004).
