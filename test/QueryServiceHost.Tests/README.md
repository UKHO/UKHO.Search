# QueryServiceHost.Tests

Automated tests for host-local query UI behavior and composition. These tests run without starting Aspire or connecting to Elasticsearch.

## Scope

- Query adapter projection of repository-owned results and generated-plan diagnostics.
- Query UI state transitions for raw searches, edited plans, validation, reset, and result selection.
- Host authentication and interactive workspace composition checks.

These are host-focused automated tests, not an end-to-end test against a running QueryServiceHost or a populated Elasticsearch index. For a live local search, follow the [QueryServiceHost verification walkthrough](../../wiki/Setup-Walkthrough.md#workflow-2a-verify-query-rule-work-in-services-mode).

## Execution

From the repository root, run:

```powershell
dotnet test test\QueryServiceHost.Tests\QueryServiceHost.Tests.csproj
```
