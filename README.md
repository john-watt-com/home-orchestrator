# home-orchestrator

Personal .NET **console Worker** that runs on a PC or Mac while the machine is awake. It talks to the same Azure SQL database as [home-dashboard](https://github.com/john-watt-com/home-dashboard). Not a Windows Service for v1; sleep means no work until you wake the machine.

## F-001 (current)

Stand up the Worker with config and a periodic **SQL health check**. See [docs/features/F-001-worker-sql-health.md](docs/features/F-001-worker-sql-health.md). Feature template: [docs/features/_TEMPLATE.md](docs/features/_TEMPLATE.md).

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
docs/features/                 # Feature docs (11-field template)
```

## Next

**F-002:** Classify Gmail and store important signals (depends on F-001).
