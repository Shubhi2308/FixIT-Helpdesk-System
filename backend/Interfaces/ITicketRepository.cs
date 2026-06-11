using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Entities;
using FixIt.Api.Helpers;

namespace FixIt.Api.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int ticketId, bool includeAuditLogs = false, CancellationToken cancellationToken = default);
    Task<PagedResult<Ticket>> GetPagedAsync(TicketFilterDto filter, TicketAccessScope scope, CancellationToken cancellationToken = default);
    Task<Ticket> AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task AddAuditLogAsync(AuditLog auditLog, CancellationToken cancellationToken = default);
    Task<int> GetDailyTicketCountAsync(DateTime date, CancellationToken cancellationToken = default);
    Task<SLARule?> GetSlaRuleByPriorityAsync(Entities.Enums.TicketPriority priority, CancellationToken cancellationToken = default);
    Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<IList<Ticket>> GetTicketsDueForEscalationAsync(CancellationToken cancellationToken = default);
    Task<IList<Ticket>> GetEscalatedTicketsAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public class TicketAccessScope
{
    public string UserId { get; set; } = string.Empty;
    public IList<string> Roles { get; set; } = new List<string>();

    public bool IsEmployeeOnly =>
        Roles.Contains(AppRoles.Employee) &&
        !Roles.Contains(AppRoles.Agent) &&
        !Roles.Contains(AppRoles.Supervisor);

    public bool IsAgent =>
        Roles.Contains(AppRoles.Agent) || Roles.Contains(AppRoles.Supervisor);

    public bool IsSupervisor => Roles.Contains(AppRoles.Supervisor);
}
