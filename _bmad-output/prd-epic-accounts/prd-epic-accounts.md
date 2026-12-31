---
title: "Accounts: consulta de contas"
template: prd-epic
label: "Epic PRD"
version: 1.3.0
status: draft
created: "2026-12-27"
updated: "2026-12-31"
sources:
  - "Pedido e DDL de bank.accounts informados na conversa em 2026-12-27"
  - "src/main/**/Customers"
  - "specs/constitution.md"
  - "dotnet-conventions.md"
---

# Accounts: consulta de contas

## Table of Contents
- [Context](#context): escopo e substantivos
- [Invariants](#invariants): regras fixas
- [Journeys and flows](#journeys-and-flows): quem consulta e como
- [Requirements](#requirements): cláusulas numeradas
- [Rules, edge cases and failure modes](#rules-edge-cases-and-failure-modes): casos de borda
- [Instrumentation](#instrumentation): medição
- [Seams](#seams): dependências
- [Chunky story slice map](#chunky-story-slice-map): stories
- [Open questions](#open-questions): pendências

## Context
<!-- open -->
**Capacidade:** consultar contas (Account) de clientes (Customer), em lista paginada ou por identificador.

**Consumidor:** um MCP, que chama a API REST.

**Incluído:**
- Lista paginada de contas, com filtros por cliente e por tipo de conta.
- Consulta de uma conta pelo identificador.

**Fora do escopo:** criar, editar e remover contas; restrição de visualização por cliente, neste momento; construir o MCP [ASSUMPTION: o MCP é feito à parte].

**Dados de uma conta:** identificador (obrigatório); cliente, agência, tipo, saldo (sem moeda informada), data de abertura e status (todos podem estar vazios no banco).

## Invariants
<!-- open -->
- **INV-1 — Somente leitura:** A capacidade Accounts DEVE apenas consultar contas.
- **INV-2 — Acesso controlado:** SE a requisição não tiver permissão de leitura de contas, ENTÃO a API DEVE recusá-la. [ASSUMPTION: permissão própria de contas] (CONST-005)
- **INV-3 — Saldo fora do log:** A API DEVE omitir o saldo de todos os logs. (CONST-004)

## Journeys and flows
<!-- open -->
[ASSUMPTION: fluxos deduzidos do consumo por MCP, ainda não confirmados]

- **UJ-1 — Contas de um cliente:** o MCP informa o identificador do cliente e, se quiser, o tipo de conta. A API devolve uma página de contas com os dados de paginação.
- **UJ-2 — Detalhe de uma conta:** o MCP informa o identificador da conta. A API devolve os dados da conta.

## Requirements
<!-- open -->

## Rules, edge cases and failure modes
<!-- open -->
| Caso | O que a API faz |
|---|---|
| Conta inexistente | Informa que não foi encontrada |
| Cliente sem contas ou inexistente no filtro | Lista vazia [ASSUMPTION] |
| Dois filtros juntos | Aplica os dois [ASSUMPTION] |
| Sem filtro | Lista todas as contas, paginadas [ASSUMPTION] |
| Página ou tamanho fora do limite (padrão 20, máximo 100) | Recusa a requisição [ASSUMPTION: igual a customers] |
| Campo vazio no banco | Omite o campo, sem trocar por zero [ASSUMPTION] |
| Ordem da lista sem pedido explícito | Identificador da conta, crescente [ASSUMPTION] |
| Data de abertura | Devolve só a data, sem hora nem fuso |

## Instrumentation
<!-- open -->

## Seams
<!-- open -->
| Outro lado | Troca | Responsável | Se indisponível |
|---|---|---|---|
| MCP | Consome as duas consultas | a definir | Sem efeito na API |
| Provedor de identidade | Emite o token com a permissão | a definir | Requisições recusadas |
| Banco do ntt-bank | Tabelas de contas e de clientes | a definir | Consultas falham |

## Product specifics
<!-- settled out: não há modelo de IA, produto de consumo, adoção por desenvolvedores externos nem hardware em jogo -->

## Changes to the parent
<!-- settled out: não há PRD pai -->

## Chunky story slice map
<!-- open -->

## Open questions
<!-- open -->
- **OQ-2 — Customers diverge do banco:** decidido em 2026-12-27: corrigir customers antes de construir Accounts, em mudança separada. Accounts fica em espera.
- **OQ-3 — Tipos de conta:** decidido em 2026-12-27: sem lista de valores; o filtro aceita qualquer texto de até 30 caracteres e um tipo inexistente devolve lista vazia.
