# Spec Delta

## Purpose

Permite consultar um customer do NTT Bank pelo seu identificador, por API REST somente leitura, com os dados do customer e as regras que valem na criação da entidade.

## ADDED Requirements

### Requirement: Consultar customer pelo id
O sistema SHALL responder `GET /v1/customers/{id}` com o customer encontrado, em um envelope `{ "data": { ... } }`, qualquer que seja o status do customer. `data` MUST trazer todos os campos: `id` (inteiro), `name`, `email`, `city`, `state` (texto), `joinDate` (data, sem hora), `createdAt` (data e hora ISO 8601 em UTC, com `+00:00`), `gender` (`Other`, `Male` ou `Female`) e `status` (`Active` ou `Inactive`). Enums MUST ser devolvidos como texto.

#### Scenario: CA-01 Customer inativo encontrado
- **GIVEN** um customer sintético com status `Inactive` e `createdAt` `2026-01-15T10:30:00+00:00`
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers/{id}` com o id desse customer
- **THEN** a resposta é 200 com `{ "data": { ... } }` contendo todos os campos
- **AND** `createdAt` é `2026-01-15T10:30:00+00:00`, `status` é `"Inactive"` e `gender` é texto

#### Scenario: CA-02 Customer ativo encontrado
- **GIVEN** um customer sintético com status `Active`
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers/{id}` com o id desse customer
- **THEN** a resposta é 200 e `data.status` é `"Active"`

### Requirement: Customer inexistente ou id inválido responde 404
O sistema SHALL responder 404 quando o id não corresponde a um customer. O corpo MUST ser um `ProblemDetails` com `errors` igual a `{ "general": ["<mensagem>"] }` e MUST NOT conter o código do erro. Id não numérico ou acima de `int.MaxValue` MUST resultar em 404 sem consultar customers. Zero e negativos MUST chegar à consulta e resultar em 404. A resposta MUST NOT ser 400.

#### Scenario: CA-03 Id inexistente
- **GIVEN** que não existe customer com o id `999`
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers/999`
- **THEN** a resposta é 404 com `ProblemDetails` e `errors` `{ "general": ["<mensagem>"] }`
- **AND** o corpo não contém o código `Customer.NotFound`

#### Scenario: CA-04 Id zero ou negativo
- **GIVEN** que não existe customer com id `0` nem `-1`
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers/0` e `GET /v1/customers/-1`
- **THEN** ambas as respostas são 404 e a consulta ao customer é executada com o id informado

#### Scenario: CA-05 Id não numérico ou acima do máximo
- **WHEN** um cliente com permissão de leitura chama `GET /v1/customers/abc` ou `GET /v1/customers/2147483648`
- **THEN** a resposta é 404 e nenhuma consulta de customer é executada

### Requirement: Acesso restrito a quem pode ler customers
O sistema SHALL exigir credencial válida e permissão de leitura de customers (scope `customers.read`) em `GET /v1/customers/{id}`. Sem credencial a resposta MUST ser 401; com credencial sem a permissão, 403. Nesses casos nenhuma consulta de customer MUST ser executada.

#### Scenario: CA-06 Sem credencial
- **WHEN** um cliente chama `GET /v1/customers/1` sem credencial
- **THEN** a resposta é 401 e nenhuma consulta de customer é executada

#### Scenario: CA-07 Sem permissão de leitura
- **GIVEN** uma credencial válida sem o scope `customers.read`
- **WHEN** o cliente chama `GET /v1/customers/1`
- **THEN** a resposta é 403 e nenhuma consulta de customer é executada

### Requirement: Nome do customer é sanitizado e validado
Ao criar um customer, o sistema SHALL remover os espaços das pontas do nome antes de validá-lo. Nome vazio após a remoção, ou com mais de 256 caracteres, MUST ser rejeitado com o erro `Customer.NameInvalid`. Nome com 256 caracteres MUST ser aceito.

#### Scenario: CA-08 Nome com espaços nas pontas
- **WHEN** um customer é criado com o nome `"  Ana Teste  "`
- **THEN** a criação tem sucesso e o nome do customer é `"Ana Teste"`

#### Scenario: CA-09 Nome vazio após trim
- **WHEN** um customer é criado com o nome `"   "`
- **THEN** a criação falha com o erro `Customer.NameInvalid`

#### Scenario: CA-10 Nome acima do limite
- **WHEN** um customer é criado com um nome de 257 caracteres
- **THEN** a criação falha com o erro `Customer.NameInvalid`

#### Scenario: CA-11 Nome no limite
- **WHEN** um customer é criado com um nome de 256 caracteres
- **THEN** a criação tem sucesso

### Requirement: E-mail do customer é sanitizado e validado
Ao criar o e-mail de um customer, o sistema SHALL remover os espaços das pontas e converter para minúsculas antes de validá-lo. E-mail vazio após a remoção, ou com mais de 100 caracteres, MUST ser rejeitado com o erro `Email.Invalid`. E-mail com 100 caracteres MUST ser aceito.

#### Scenario: CA-12 E-mail com espaços e maiúsculas
- **WHEN** um e-mail é criado com o valor `"  Ana@Example.com "`
- **THEN** a criação tem sucesso e o e-mail é `ana@example.com`

#### Scenario: CA-13 E-mail vazio após trim
- **WHEN** um e-mail é criado com o valor `"   "`
- **THEN** a criação falha com o erro `Email.Invalid`

#### Scenario: CA-14 E-mail acima do limite
- **WHEN** um e-mail é criado com 101 caracteres
- **THEN** a criação falha com o erro `Email.Invalid`

#### Scenario: CA-15 E-mail no limite
- **WHEN** um e-mail é criado com 100 caracteres
- **THEN** a criação tem sucesso

### Requirement: Estado inicial do customer
Ao criar um customer, o sistema SHALL guardar `name` (sanitizado), `email`, `city`, `state`, `joinDate` e `gender` informados, definir `createdAt` com o instante recebido na criação e definir `status` como `Inactive`. Nenhuma propriedade MUST poder ser alterada depois da criação.

#### Scenario: CA-16 Customer criado com todos os dados
- **GIVEN** nome, e-mail válido, cidade, estado, data de adesão e gênero sintéticos, e o instante `2026-01-15T10:30:00+00:00`
- **WHEN** um customer é criado
- **THEN** a criação tem sucesso
- **AND** os dados informados são preservados, `createdAt` é o instante recebido e `status` é `Inactive`
