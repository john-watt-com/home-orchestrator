# Backlog

Living list of `home-orchestrator` work. This file is the source of truth, not chat.

Update it when something starts, finishes, or changes order. Commit and push so another machine or a new chat sees the same list.

Feature write-ups live in [`docs/features/`](features/). Use the [11-field template](features/_TEMPLATE.md). Dashboard work stays in [`home-dashboard`](https://github.com/john-watt-com/home-dashboard) [`docs/backlog.md`](https://github.com/john-watt-com/home-dashboard/blob/main/docs/backlog.md).

## What this is

A personal .NET Worker that runs on a PC or Mac while the machine is awake. It is the background process for home automation that the dashboard does not do itself.

It talks to the same Azure SQL database as `home-dashboard`: `home-dashboard-sql` on `johnwatt-bi-dev.database.windows.net`. The dashboard stays the UI. This repo is a separate process, with its own secrets and its own release.

v1 shape, already chosen:

- Console host plus `BackgroundService`. Start with `dotnet run`. Ctrl+C stops it.
- Windows and Mac share the same solution. Linux is fine for a dev check.
- Sleep is accepted. No work while the machine sleeps. Catch-up on wake is enough for v1.
- Not a Windows Service and not `launchd` for v1.
- No UI in this repo.

## Resume here

Checkpoint **2026-12-18**.

F-001 is in the repo: the Worker starts, loads config, and runs a periodic SQL health check. The F-001 acceptance boxes are still unchecked. Treat that feature as **built, not verified**.

Do not put the SQL password in chat. Do not commit `.env` or `.env.local`.

### Built

Commit `ecb42a4` on `main`, 2026-11-24: `F-001: console Worker with SQL health check`.

- Solution: `HomeOrchestrator.sln`
- `src/HomeOrchestrator.Worker/` — host, `.env` load, SQL health check, heartbeat loop
- `src/HomeOrchestrator.Core/` — options, health-check interface, result type
- Config: `SQL_CONNECTION_STRING` from the environment, or from repo-root `.env` / `.env.local`, or `ConnectionStrings:HomeDashboard`
- Interval: `Orchestrator:HeartbeatIntervalSeconds`, default 60, minimum 5 in the loop
- Health check: open SQL, `SELECT 1`, log success or failure
- Optional write: if `dbo.OrchestratorHeartbeat` exists, insert `HostName`, `CheckedAt`, `Ok`, `Detail`
- `db/schema.sql` creates that heartbeat table and is safe to re-run
- Feature docs: [`F-001-worker-sql-health.md`](features/F-001-worker-sql-health.md) and [`_TEMPLATE.md`](features/_TEMPLATE.md)

Not in the repo yet: Gmail, Yahoo, AI classify, mail or signal tables, dashboard writes from mail, notifications.

### Not verified

F-001 acceptance, still open:

- [ ] `dotnet run` stays up
- [ ] The Worker log shows a successful SQL check on an interval
- [ ] Ctrl+C stops the process cleanly
- [ ] Config and secrets are not committed
- [x] The F-001 feature doc lives under `docs/features/`

The run checks need a machine with the .NET 8 SDK, a real `SQL_CONNECTION_STRING`, and Azure SQL firewall access for that machine’s IP. This cloud checkout has no .NET SDK and no SQL password, so those boxes stay open.

## Next

1. Verify F-001 on a machine that can reach Azure SQL. Check the boxes in the F-001 doc when that run succeeds.
2. Lock the F-002 decisions below, then write [`docs/features/F-002-…`](features/) before any Gmail or AI code.

F-002, as currently named in the README: **Classify Gmail and store important signals**. It depends on F-001. Do not start it while those decisions are open.

## Open decisions

These were left open in the 2026-11-24 planning notes. The repo does not lock them.

| # | Decision | Options | Needed before |
|---|---|---|---|
| 1 | Write path for a mail signal | Direct Azure SQL, or the dashboard HTTPS API | F-002 |
| 2 | First mail provider | Gmail only, or Gmail and Yahoo | F-002. The README currently names Gmail. Yahoo was in the earlier plan. F-001 lists both as out of scope for the health check. |
| 3 | AI provider for classify | OpenAI API, or Gemini API | F-002 |
| 4 | Where a stored signal lives | A new table, or a Today `Item` through the existing dashboard API | F-002. Dashboard Today is `Item` + `Recurrence` + `Entry`. A mail signal is not that model unless we decide it is. |

F-001 already writes heartbeats with direct SQL. That choice covers the health check. It does not settle decision 1 for mail.

## Later

Discussed on 2026-11-24. Not scheduled. Do not build these as part of F-001 or F-002 unless a later feature doc says so.

- Yahoo, if F-002 is Gmail only
- Optional local OS notification while the machine is awake
- The larger solution layout from planning: Mail, Ai, Data, and Windows/Mac notification projects
- Always-on hosting, such as a Mac mini or a cloud host. That is a later host change if the Worker stays a plain `BackgroundService`.
- Windows Service or `launchd`

## Out of scope for v1

- Dashboard UI changes in `home-dashboard`
- Running while the machine sleeps
- Watch notification guarantee
- Computer use (Gemini, ChatGPT, Muse). Classification, when it exists, uses an HTTP model API.
- Shortcuts as the brain
- A settings UI, tray icon, MAUI, WinForms, or WPF

## Done

- Separate repo `john-watt-com/home-orchestrator`, apart from `home-dashboard`
- Feature template and F-001 feature doc
- Console Worker scaffold with config load and SQL health check
- Optional `OrchestratorHeartbeat` schema
