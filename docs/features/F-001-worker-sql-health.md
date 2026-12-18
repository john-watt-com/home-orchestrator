# Feature: Stand up console Worker with config and SQL health check

## Purpose

Prove the orchestrator host runs on PC/Mac while awake, loads secrets/config, and can reach the same Azure SQL world as `home-dashboard`. Everything else hangs off this.

## Actor / trigger

You start the process (`dotnet run` / console). Timer loop while the process is alive.

## Behavior

Process starts → load config → open SQL connection → periodic health check (`SELECT 1`, optional heartbeat insert) → log success/failure → keep running until you stop it. No mail, no AI.

## Inputs

- `SQL_CONNECTION_STRING` (env or `.env` / user secrets)
- `Orchestrator:HeartbeatIntervalSeconds` (config; default 60)

## Outputs

- Console logs
- Optional rows in `dbo.OrchestratorHeartbeat` (after `db/schema.sql`)

## Tech

.NET 8+ Worker Service (console host + `BackgroundService`); `Microsoft.Data.SqlClient`; Windows and macOS.

## Constraints

Console host, not Windows Service; no work while machine sleeps; no UI; no Watch/notify; not deployed inside SWA.

## Depends on

- Azure SQL `home-dashboard-sql` reachable from the machine running the Worker
- GitHub repo `john-watt-com/home-orchestrator`

## Acceptance

- [ ] `dotnet run` stays up on Windows or Mac (or Linux for CI/dev)
- [ ] Worker log shows successful SQL check on an interval
- [ ] Stopping the process is clean (Ctrl+C)
- [ ] Config/secrets are not committed
- [x] This Feature doc lives under `docs/features/`

## Out of scope

- Gmail/Yahoo
- AI classify
- Dashboard UI changes
- Windows Service / `launchd`
- Notifications
- Computer use (Gemini/ChatGPT/Muse)
