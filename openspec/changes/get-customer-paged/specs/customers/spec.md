# Spec Delta

## Purpose

Permite consultar customers do NTT Bank por API REST somente leitura, incluindo a listagem paginada, filtrada e ordenada.

## ADDED Requirements

### Requirement: Listar customers paginados
O sistema SHALL responder `GET /v1/customers` com 200 e o envelope `{ "data": [ ... ], "pagination": { ... } }`. A query aceita `page` (padrão 1, mínimo 1, sem teto) e `pageSize` (padrão 20, de 1 a 100). Página sem resultados MUST ser 200 com `data` vazio. O endpoint MUST NOT responder 404.

#### Scenario: CA-17 Listagem sem parâmetros
- **GIVEN** customers sintéticos, um deles com `createdAt` `2026-01-15T10:30:00+00:00`
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers`
- **THEN** a resposta é 200 com os itens em `data`
- **AND** `pagination` descreve a página devolvida
- **AND** a consulta usa `page` 1, `pageSize` 20, ordem por `id` `Ascending` e nenhum filtro

#### Scenario: CA-18 Página sem resultados
- **GIVEN** uma consulta que não encontra customers
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers`
- **THEN** a resposta é 200, `data` é `[]` e `pagination.totalElements` é `0`

#### Scenario: CA-19 Paginação informada nos limites
- **WHEN** um cliente com permissão de leitura chama a listagem com `pageSize=1`, com `pageSize=100` ou com `page=1000000`
- **THEN** a resposta é 200 e a consulta usa os valores informados

#### Scenario: CA-20 Recorte da página
- **GIVEN** cinco customers sintéticos
- **WHEN** é pedida a página 2 com `pageSize` 2
- **THEN** são devolvidos o terceiro e o quarto customers da ordenação
- **AND** uma página além do total, inclusive `page` `2147483647` com `pageSize` 100, vem vazia

### Requirement: Contrato dos itens e da paginação
Cada item de `data` SHALL trazer `id` (inteiro), `name`, `email`, `city`, `state` (texto), `joinDate` (data sem hora), `createdAt` (ISO 8601 UTC, `+00:00`), `gender` (`Gender`: `Other`, `Male`, `Female`) e `status` (`CustomerStatus`: `Active`, `Inactive`), com enums como texto. `pagination` SHALL trazer `page`, `pageSize`, `totalPages`, `totalElements`, `isFirstPage`, `isLastPage`, `hasNextPage`, `hasBackPage`, `nextPage` e `backPage`; campo nulo é omitido.

#### Scenario: CA-38 Campos do item e da paginação
- **GIVEN** um customer sintético com `createdAt` `2026-01-15T10:30:00+00:00`
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers`
- **THEN** o item traz todos os campos, `gender` e `status` como texto e `createdAt` `2026-01-15T10:30:00+00:00`
- **AND** `pagination` traz os valores da página consultada, sem campos nulos

### Requirement: Parâmetros inválidos respondem 400
O sistema SHALL responder 400, sem consultar customers, para `page` abaixo de 1, `pageSize` fora de 1 a 100, `orderBy` fora da lista, valor fora de um enum ou formato inválido. Regra de validação MUST devolver `ValidationProblem`; erro de binding usa o corpo padrão do ASP.NET Core, e nele só o status é contrato. Não há códigos `Tipo.Motivo`.

#### Scenario: CA-21 Paginação fora dos limites
- **WHEN** um cliente com permissão de leitura envia `page=0`, `page=-1`, `pageSize=0`, `pageSize=-1` ou `pageSize=101`
- **THEN** a resposta é 400 com `ValidationProblem` e nenhuma consulta de customer é executada

#### Scenario: CA-22 Campo de ordenação fora da lista
- **WHEN** um cliente com permissão de leitura envia `orderBy=email`
- **THEN** a resposta é 400 com `ValidationProblem` e nenhuma consulta de customer é executada

#### Scenario: CA-23 Valor fora do enum
- **WHEN** um cliente com permissão de leitura envia `gender=99`, `status=99`, `order=5` ou `status=Unknown`
- **THEN** a resposta é 400 e nenhuma consulta de customer é executada

#### Scenario: CA-24 Formato inválido
- **WHEN** um cliente com permissão de leitura envia `page=abc` ou `pageSize=abc`
- **THEN** a resposta é 400 e nenhuma consulta de customer é executada

### Requirement: Filtrar por gênero e status
O sistema SHALL aceitar os filtros opcionais `gender` (`Gender`) e `status` (`CustomerStatus`). Sem filtro, MUST considerar todos os customers; com um ou dois filtros, só os que atendem a todos os informados. Os enums da query, inclusive `order`, seguem o padrão do ASP.NET Core: nome em qualquer caixa ou número válido.

#### Scenario: CA-25 Sem filtro
- **GIVEN** customers sintéticos de gêneros e status diferentes
- **WHEN** a listagem é pedida sem filtro
- **THEN** todos são considerados

#### Scenario: CA-26 Filtro por gênero
- **GIVEN** customers sintéticos de gêneros diferentes
- **WHEN** a listagem é pedida com `gender` `Female`
- **THEN** só os customers `Female` são considerados

#### Scenario: CA-27 Filtro por status
- **GIVEN** customers sintéticos `Active` e `Inactive`
- **WHEN** a listagem é pedida com `status` `Active`
- **THEN** só os customers `Active` são considerados

#### Scenario: CA-28 Filtros combinados
- **GIVEN** customers sintéticos de gêneros e status diferentes
- **WHEN** a listagem é pedida com `gender` `Female` e `status` `Active`
- **THEN** só são considerados os que atendem aos dois filtros

#### Scenario: CA-29 Enum por nome em outra caixa ou por número
- **WHEN** um cliente com permissão de leitura envia `gender=female&status=0&order=descending`
- **THEN** a resposta é 200 e a consulta usa `Female`, `Active` e `Descending`

### Requirement: Ordenação estável
O sistema SHALL ordenar por `orderBy` (`id`, `name` ou `createdAt`, sem diferenciar maiúsculas; padrão `id`) e `order` (`Ascending` ou `Descending`; padrão `Ascending`). Empates MUST ser resolvidos por `id` crescente, nas duas direções, para a paginação ser estável. A ordenação é aplicada antes do recorte da página.

#### Scenario: CA-30 Ordem por id
- **GIVEN** customers sintéticos fora de ordem
- **WHEN** a listagem é pedida com `orderBy` `id`
- **THEN** a ordem é por `id` crescente em `Ascending` e decrescente em `Descending`

#### Scenario: CA-31 Ordem por nome
- **GIVEN** customers sintéticos com nomes diferentes
- **WHEN** a listagem é pedida com `orderBy` `name`
- **THEN** a ordem segue o nome na direção pedida

#### Scenario: CA-32 Ordem por data de criação
- **GIVEN** customers sintéticos com `createdAt` diferentes
- **WHEN** a listagem é pedida com `orderBy` `createdAt`
- **THEN** a ordem segue `createdAt` na direção pedida

#### Scenario: CA-33 Desempate por id
- **GIVEN** customers sintéticos com o mesmo nome ou o mesmo `createdAt`
- **WHEN** a listagem é ordenada por esse campo, em `Ascending` ou `Descending`
- **THEN** os empatados vêm por `id` crescente

#### Scenario: CA-34 Campo de ordenação em outra caixa
- **WHEN** a listagem é pedida com `orderBy` `NAME` ou `createdat`
- **THEN** o pedido é aceito e a ordenação usa o campo correspondente

### Requirement: Acesso à listagem restrito a quem pode ler customers
O sistema SHALL exigir credencial válida e permissão de leitura de customers (scope `customers.read`) em `GET /v1/customers`. Sem credencial a resposta MUST ser 401; sem a permissão, 403. Nesses casos nenhuma consulta de customer MUST ser executada.

#### Scenario: CA-35 Sem credencial
- **WHEN** um cliente chama `GET /v1/customers` sem credencial
- **THEN** a resposta é 401 e nenhuma consulta de customer é executada

#### Scenario: CA-36 Sem permissão de leitura
- **GIVEN** uma credencial válida sem o scope `customers.read`
- **WHEN** o cliente chama `GET /v1/customers`
- **THEN** a resposta é 403 e nenhuma consulta de customer é executada

### Requirement: Resposta 400 documentada
A documentação das respostas de `GET /v1/customers` SHALL declarar o status 400.

#### Scenario: CA-37 Metadados da rota
- **WHEN** os metadados de resposta de `GET /v1/customers` são inspecionados
- **THEN** o status 400 está declarado
