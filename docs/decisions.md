# Design decisions

## 1. Code decides project health, the model explains it
RAG status is calculated by StatusRules (pure C#, unit-tested). The agent receives
the result plus a list of reasons and only explains it. This keeps status
deterministic, auditable and testable.

## 2. DTOs instead of EF entities in tool results
Avoids JSON reference loops (Project <-> Task) and keeps the tool contract stable
if the database schema changes.

## 3. Errors that guide the model
Tool errors use McpException with a next step ("call list_projects"), so the
agent can recover by itself.

## 4. TimeProvider instead of DateTime.Now
Makes date-dependent rules testable with fixed dates.