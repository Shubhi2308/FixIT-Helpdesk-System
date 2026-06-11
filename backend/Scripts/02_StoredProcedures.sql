-- FixIt Initial Database Schema
-- Run after EF Core migration or use as reference

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'FixItDb')
BEGIN
    CREATE DATABASE FixItDb;
END
GO

USE FixItDb;
GO

-- Stored Procedure: Get Breached Tickets
CREATE OR ALTER PROCEDURE sp_GetBreachedTickets
    @FromDate DATETIME2 = NULL,
    @ToDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.TicketId,
        t.TicketNumber,
        t.Title,
        t.Priority,
        t.Status,
        t.DueDate,
        t.Escalated,
        t.EscalatedAt,
        t.CreatedAt,
        c.CategoryName,
        creator.FullName AS CreatedByName,
        assignee.FullName AS AssignedToName
    FROM Tickets t
    INNER JOIN Categories c ON t.CategoryId = c.CategoryId
    INNER JOIN ApplicationUsers creator ON t.CreatedByUserId = creator.Id
    LEFT JOIN ApplicationUsers assignee ON t.AssignedToUserId = assignee.Id
    WHERE t.Escalated = 1
      AND t.Status NOT IN ('Resolved', 'Closed')
      AND (@FromDate IS NULL OR t.EscalatedAt >= @FromDate)
      AND (@ToDate IS NULL OR t.EscalatedAt <= @ToDate)
    ORDER BY t.EscalatedAt DESC;
END
GO

-- Stored Procedure: Average Resolution Time
CREATE OR ALTER PROCEDURE sp_GetAverageResolutionTime
    @FromDate DATETIME2 = NULL,
    @ToDate DATETIME2 = NULL,
    @CategoryId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.Priority,
        c.CategoryName,
        COUNT(*) AS TotalResolved,
        AVG(DATEDIFF(MINUTE, t.CreatedAt, t.ResolvedAt)) AS AvgResolutionMinutes,
        AVG(DATEDIFF(HOUR, t.CreatedAt, t.ResolvedAt)) AS AvgResolutionHours
    FROM Tickets t
    INNER JOIN Categories c ON t.CategoryId = c.CategoryId
    WHERE t.ResolvedAt IS NOT NULL
      AND t.Status IN ('Resolved', 'Closed')
      AND (@FromDate IS NULL OR t.ResolvedAt >= @FromDate)
      AND (@ToDate IS NULL OR t.ResolvedAt <= @ToDate)
      AND (@CategoryId IS NULL OR t.CategoryId = @CategoryId)
    GROUP BY t.Priority, c.CategoryName
    ORDER BY t.Priority;
END
GO

-- Stored Procedure: Agent Performance
CREATE OR ALTER PROCEDURE sp_GetAgentPerformance
    @FromDate DATETIME2 = NULL,
    @ToDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Id AS AgentId,
        u.FullName AS AgentName,
        u.Department,
        COUNT(t.TicketId) AS TotalAssigned,
        SUM(CASE WHEN t.Status IN ('Resolved', 'Closed') THEN 1 ELSE 0 END) AS TotalResolved,
        SUM(CASE WHEN t.Escalated = 1 THEN 1 ELSE 0 END) AS TotalEscalated,
        AVG(CASE WHEN t.ResolvedAt IS NOT NULL
            THEN DATEDIFF(HOUR, t.CreatedAt, t.ResolvedAt) END) AS AvgResolutionHours
    FROM ApplicationUsers u
    INNER JOIN UserRoles ur ON u.Id = ur.UserId
    INNER JOIN Roles r ON ur.RoleId = r.Id AND r.Name = 'Agent'
    LEFT JOIN Tickets t ON t.AssignedToUserId = u.Id
        AND (@FromDate IS NULL OR t.CreatedAt >= @FromDate)
        AND (@ToDate IS NULL OR t.CreatedAt <= @ToDate)
    GROUP BY u.Id, u.FullName, u.Department
    ORDER BY TotalResolved DESC;
END
GO
