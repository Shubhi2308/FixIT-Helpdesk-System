using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Entities;
using FixIt.Api.Entities.Enums;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FixIt.Api.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly Data.ApplicationDbContext _context;

    public TicketRepository(Data.ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(int ticketId, bool includeAuditLogs = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedToUser)
            .AsQueryable();

        if (includeAuditLogs)
        {
            query = query
                .Include(t => t.AuditLogs.OrderByDescending(a => a.ChangedAt))
                    .ThenInclude(a => a.ChangedByUser);
        }

        return await query.FirstOrDefaultAsync(t => t.TicketId == ticketId, cancellationToken);
    }

    public async Task<PagedResult<Ticket>> GetPagedAsync(
        TicketFilterDto filter,
        TicketAccessScope scope,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedToUser)
            .AsNoTracking()
            .AsQueryable();

        if (scope.IsEmployeeOnly)
        {
            query = query.Where(t => t.CreatedByUserId == scope.UserId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Status) &&
            Enum.TryParse<TicketStatus>(filter.Status, true, out var status))
        {
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.Priority) &&
            Enum.TryParse<TicketPriority>(filter.Priority, true, out var priority))
        {
            query = query.Where(t => t.Priority == priority);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.AssignedToUserId))
        {
            query = query.Where(t => t.AssignedToUserId == filter.AssignedToUserId);
        }

        if (filter.Escalated.HasValue)
        {
            query = query.Where(t => t.Escalated == filter.Escalated.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(search) ||
                t.Description.ToLower().Contains(search) ||
                t.TicketNumber.ToLower().Contains(search));
        }

        query = ApplySorting(query, filter.SortBy, filter.SortDirection);

        var totalCount = await query.CountAsync(cancellationToken);
        var pageNumber = Math.Max(1, filter.PageNumber);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Ticket>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<Ticket> AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await _context.Tickets.AddAsync(ticket, cancellationToken);
        return ticket;
    }

    public Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        ticket.UpdatedAt = DateTime.UtcNow;
        _context.Tickets.Update(ticket);
        return Task.CompletedTask;
    }

    public async Task AddAuditLogAsync(AuditLog auditLog, CancellationToken cancellationToken = default)
    {
        await _context.AuditLogs.AddAsync(auditLog, cancellationToken);
    }

    public async Task<int> GetDailyTicketCountAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        return await _context.Tickets.CountAsync(
            t => t.CreatedAt >= start && t.CreatedAt < end,
            cancellationToken);
    }

    public async Task<SLARule?> GetSlaRuleByPriorityAsync(TicketPriority priority, CancellationToken cancellationToken = default)
    {
        return await _context.SLARules
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Priority == priority && r.IsActive, cancellationToken);
    }

    public async Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId && c.IsActive, cancellationToken);
    }

    public async Task<IList<Ticket>> GetTicketsDueForEscalationAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        return await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedToUser)
            .Where(t => !t.Escalated
                && t.Status != TicketStatus.Resolved
                && t.Status != TicketStatus.Closed
                && t.DueDate < now)
            .ToListAsync(cancellationToken);
    }

    public async Task<IList<Ticket>> GetEscalatedTicketsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedToUser)
            .Where(t => t.Escalated
                && t.Status != TicketStatus.Resolved
                && t.Status != TicketStatus.Closed)
            .OrderByDescending(t => t.EscalatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Ticket> ApplySorting(IQueryable<Ticket> query, string sortBy, string sortDirection)
    {
        var descending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);

        return sortBy.ToLowerInvariant() switch
        {
            "priority" => descending
                ? query.OrderByDescending(t => t.Priority).ThenByDescending(t => t.CreatedAt)
                : query.OrderBy(t => t.Priority).ThenByDescending(t => t.CreatedAt),
            "status" => descending
                ? query.OrderByDescending(t => t.Status).ThenByDescending(t => t.CreatedAt)
                : query.OrderBy(t => t.Status).ThenByDescending(t => t.CreatedAt),
            "duedate" => descending
                ? query.OrderByDescending(t => t.DueDate)
                : query.OrderBy(t => t.DueDate),
            "title" => descending
                ? query.OrderByDescending(t => t.Title)
                : query.OrderBy(t => t.Title),
            _ => descending
                ? query.OrderByDescending(t => t.CreatedAt)
                : query.OrderBy(t => t.CreatedAt)
        };
    }
}
