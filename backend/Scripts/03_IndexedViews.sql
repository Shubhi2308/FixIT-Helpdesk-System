USE FixItDb;
GO

-- Indexed View: Ticket KPI Summary
CREATE OR ALTER VIEW vw_TicketKpiSummary
WITH SCHEMABINDING
AS
SELECT
    t.Status,
    t.Priority,
    t.CategoryId,
    COUNT_BIG(*) AS TicketCount
FROM dbo.Tickets t
GROUP BY t.Status, t.Priority, t.CategoryId;
GO

CREATE UNIQUE CLUSTERED INDEX IX_vw_TicketKpiSummary
ON vw_TicketKpiSummary (Status, Priority, CategoryId);
GO

-- Indexed View: Daily Ticket Stats
CREATE OR ALTER VIEW vw_DailyTicketStats
WITH SCHEMABINDING
AS
SELECT
    CAST(t.CreatedAt AS DATE) AS TicketDate,
    t.Status,
    COUNT_BIG(*) AS TicketCount
FROM dbo.Tickets t
GROUP BY CAST(t.CreatedAt AS DATE), t.Status;
GO

CREATE UNIQUE CLUSTERED INDEX IX_vw_DailyTicketStats
ON vw_DailyTicketStats (TicketDate, Status);
GO

-- Indexed View: SLA Breach Summary
CREATE OR ALTER VIEW vw_SlaBreachSummary
WITH SCHEMABINDING
AS
SELECT
    t.Priority,
    COUNT_BIG(*) AS TotalTickets,
    SUM(CASE WHEN t.Escalated = 1 THEN 1 ELSE 0 END) AS BreachedCount
FROM dbo.Tickets t
WHERE t.Status NOT IN ('Closed')
GROUP BY t.Priority;
GO

CREATE UNIQUE CLUSTERED INDEX IX_vw_SlaBreachSummary
ON vw_SlaBreachSummary (Priority);
GO
