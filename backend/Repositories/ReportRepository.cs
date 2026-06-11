using FixIt.Api.Data;
using FixIt.Api.DTOs.Reports;
using FixIt.Api.Entities.Enums;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FixIt.Api.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;

    public ReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardKpiDto> GetDashboardKpisAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        var tickets = _context.Tickets.AsNoTracking();
        var today = DateTime.UtcNow.Date;

        var total = await tickets.CountAsync(cancellationToken);
        var open = await tickets.CountAsync(t => t.Status == TicketStatus.Open, cancellationToken);
        var inProgress = await tickets.CountAsync(t => t.Status == TicketStatus.InProgress, cancellationToken);
        var pending = await tickets.CountAsync(t => t.Status == TicketStatus.Pending, cancellationToken);
        var resolved = await tickets.CountAsync(t => t.Status == TicketStatus.Resolved, cancellationToken);
        var closed = await tickets.CountAsync(t => t.Status == TicketStatus.Closed, cancellationToken);
        var escalated = await tickets.CountAsync(t => t.Escalated && t.Status != TicketStatus.Closed, cancellationToken);

        var createdToday = await tickets.CountAsync(t => t.CreatedAt >= today, cancellationToken);
        var resolvedToday = await tickets.CountAsync(
            t => t.ResolvedAt >= today, cancellationToken);

        var periodTickets = await tickets
            .Where(t => t.CreatedAt >= fromDate && t.CreatedAt <= toDate)
            .ToListAsync(cancellationToken);

        var breachCount = periodTickets.Count(t => t.Escalated);
        var slaBreachPct = periodTickets.Count > 0
            ? Math.Round(breachCount / (double)periodTickets.Count * 100, 1)
            : 0;

        var resolvedTickets = await tickets
            .Where(t => t.ResolvedAt != null)
            .Select(t => new { t.CreatedAt, t.ResolvedAt })
            .ToListAsync(cancellationToken);

        var avgHours = resolvedTickets.Count > 0
            ? Math.Round(resolvedTickets.Average(t =>
                (t.ResolvedAt!.Value - t.CreatedAt).TotalHours), 1)
            : 0;

        return new DashboardKpiDto
        {
            TotalTickets = total,
            OpenTickets = open,
            InProgressTickets = inProgress,
            PendingTickets = pending,
            ResolvedTickets = resolved,
            ClosedTickets = closed,
            EscalatedTickets = escalated,
            TicketsCreatedToday = createdToday,
            TicketsResolvedToday = resolvedToday,
            SlaBreachPercentage = slaBreachPct,
            AverageResolutionHours = avgHours
        };
    }

    public async Task<TicketStatisticsDto> GetTicketStatisticsAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        var ticketsInRange = await _context.Tickets
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.CreatedAt >= fromDate && t.CreatedAt <= toDate)
            .ToListAsync(cancellationToken);

        var ticketsPerDay = ticketsInRange
            .GroupBy(t => t.CreatedAt.Date)
            .Select(g => new DailyTicketStatDto
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Created = g.Count(),
                Resolved = g.Count(t => t.ResolvedAt.HasValue && t.ResolvedAt.Value.Date == g.Key)
            })
            .OrderBy(d => d.Date)
            .ToList();

        // Fill missing days with zero counts
        var allDays = Enumerable.Range(0, (toDate.Date - fromDate.Date).Days + 1)
            .Select(i => fromDate.Date.AddDays(i))
            .ToList();

        ticketsPerDay = allDays.Select(day =>
        {
            var existing = ticketsPerDay.FirstOrDefault(d => d.Date == day.ToString("yyyy-MM-dd"));
            if (existing != null) return existing;

            var resolvedOnDay = ticketsInRange.Count(t =>
                t.ResolvedAt.HasValue && t.ResolvedAt.Value.Date == day);

            return new DailyTicketStatDto
            {
                Date = day.ToString("yyyy-MM-dd"),
                Created = 0,
                Resolved = resolvedOnDay
            };
        }).ToList();

        var byCategory = ticketsInRange
            .GroupBy(t => t.Category.CategoryName)
            .Select(g => new CategoryStatDto { CategoryName = g.Key, Count = g.Count() })
            .OrderByDescending(c => c.Count)
            .ToList();

        var byStatus = await _context.Tickets
            .AsNoTracking()
            .GroupBy(t => t.Status)
            .Select(g => new StatusStatDto
            {
                Status = TicketStatusHelper.ToDisplayString(g.Key),
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        var byPriority = ticketsInRange
            .GroupBy(t => t.Priority)
            .Select(g => new PriorityStatDto { Priority = g.Key.ToString(), Count = g.Count() })
            .OrderByDescending(p => p.Count)
            .ToList();

        var avgResolution = await _context.Tickets
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.ResolvedAt != null
                && t.ResolvedAt >= fromDate
                && t.ResolvedAt <= toDate)
            .ToListAsync(cancellationToken);

        var avgResolutionStats = avgResolution
            .GroupBy(t => new { t.Priority, t.Category.CategoryName })
            .Select(g => new AvgResolutionStatDto
            {
                Priority = g.Key.Priority.ToString(),
                CategoryName = g.Key.CategoryName,
                TotalResolved = g.Count(),
                AvgResolutionHours = Math.Round(g.Average(t =>
                    (t.ResolvedAt!.Value - t.CreatedAt).TotalHours), 1)
            })
            .OrderBy(a => a.Priority)
            .ToList();

        return new TicketStatisticsDto
        {
            TicketsPerDay = ticketsPerDay,
            TicketsByCategory = byCategory,
            TicketsByStatus = byStatus,
            TicketsByPriority = byPriority,
            AvgResolutionTime = avgResolutionStats
        };
    }

    public async Task<IList<AgentPerformanceDto>> GetAgentPerformanceAsync(
        DateTime? fromDate,
        DateTime? toDate,
        CancellationToken cancellationToken = default)
    {
        var agentUserIds = await _context.UserRoles
            .Join(_context.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { ur.UserId, r.Name })
            .Where(x => x.Name == AppRoles.Agent || x.Name == AppRoles.Supervisor)
            .Select(x => x.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var agents = await _context.Users
            .AsNoTracking()
            .Where(u => agentUserIds.Contains(u.Id)
                && u.IsActive
                && u.Email != AppUsers.SystemEmail)
            .ToListAsync(cancellationToken);

        var result = new List<AgentPerformanceDto>();

        foreach (var agent in agents)
        {
            var query = _context.Tickets.AsNoTracking()
                .Where(t => t.AssignedToUserId == agent.Id);

            if (fromDate.HasValue)
            {
                query = query.Where(t => t.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(t => t.CreatedAt <= toDate.Value);
            }

            var assigned = await query.CountAsync(cancellationToken);
            var resolved = await query.CountAsync(
                t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed,
                cancellationToken);
            var escalated = await query.CountAsync(t => t.Escalated, cancellationToken);

            var resolvedTickets = await query
                .Where(t => t.ResolvedAt != null)
                .Select(t => new { t.CreatedAt, t.ResolvedAt })
                .ToListAsync(cancellationToken);

            double? avgHours = resolvedTickets.Count > 0
                ? Math.Round(resolvedTickets.Average(t =>
                    (t.ResolvedAt!.Value - t.CreatedAt).TotalHours), 1)
                : null;

            result.Add(new AgentPerformanceDto
            {
                AgentId = agent.Id,
                AgentName = agent.FullName,
                Department = agent.Department,
                TotalAssigned = assigned,
                TotalResolved = resolved,
                TotalEscalated = escalated,
                AvgResolutionHours = avgHours,
                ResolutionRate = assigned > 0 ? Math.Round(resolved / (double)assigned * 100, 1) : 0
            });
        }

        return result.OrderByDescending(a => a.TotalResolved).ToList();
    }
}
