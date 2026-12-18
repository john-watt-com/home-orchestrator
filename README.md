# home-orchestrator

Personal .NET **console Worker** that runs on a PC or Mac while the machine is awake. It talks to the same Azure SQL database as [home-dashboard](https://github.com/john-watt-com/home-dashboard). Not a Windows Service for v1; sleep means no work until you wake the machine.

**Resume:** [docs/backlog.md](docs/backlog.md). That file is the source of truth for what is built, what is next, and which decisions are still open.

## F-001 (current)

Stand up the Worker with config and a periodic **SQL health check**. See [docs/features/F-001-worker-sql-health.md](docs/features/F-001-worker-sql-health.md). Feature template: [docs/features/_TEMPLATE.md](docs/features/_TEMPLATE.md). The code is in the repo. Acceptance is still unverified; see the backlog.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows or macOS)
- Azure SQL `home-dashboard-sql` reachable (firewall allows your client IP)

## Setup

```bash
cp .env.example .env
# Edit .env — set SQL_CONNECTION_STRING (same as home-dashboard .env.local)
```

Optional heartbeat table (safe to re-run):

```sql
-- run db/schema.sql in Azure Query editor / SSMS
```

## Run

```bash
dotnet restore
dotnet run --project src/HomeOrchestrator.Worker
```

You should see `SQL health OK` on an interval. Ctrl+C stops cleanly.

Connection string resolution order:

1. Environment variable `SQL_CONNECTION_STRING` (also loaded from repo-root `.env` / `.env.local` if present)
2. `ConnectionStrings:HomeDashboard` in appsettings

Do not commit `.env` or real passwords.

## Solution layout

```
src/HomeOrchestrator.Worker/   # host + SQL health + loop
src/HomeOrchestrator.Core/     # options + interfaces
db/schema.sql                  # optional OrchestratorHeartbeat
docs/backlog.md                # Living work list
docs/features/                 # Feature docs (11-field template)
```

## Next

See [docs/backlog.md](docs/backlog.md). Verify F-001 first. Then lock the F-002 decisions and write that feature doc. F-002, as currently named: Classify Gmail and store important signals. It depends on F-001.
