-- F-001: optional heartbeat table for SQL health writes.
-- Safe to re-run. Apply in Azure Query editor / SSMS against home-dashboard-sql.

IF OBJECT_ID(N'dbo.OrchestratorHeartbeat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrchestratorHeartbeat
    (
        Id         INT            NOT NULL IDENTITY(1, 1) CONSTRAINT PK_OrchestratorHeartbeat PRIMARY KEY,
        HostName   NVARCHAR(128)  NOT NULL,
        CheckedAt  DATETIME2      NOT NULL,
        Ok         BIT            NOT NULL,
        Detail     NVARCHAR(500)  NULL
    );
END
GO
