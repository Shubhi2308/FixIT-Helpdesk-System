using FixIt.Api.Entities.Enums;

namespace FixIt.Api.Entities;

public class AuditLog
{
    public int LogId { get; set; }
    public int TicketId { get; set; }
    public TicketStatus? OldStatus { get; set; }
    public TicketStatus? NewStatus { get; set; }
    public string? Action { get; set; }
    public string? Details { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public Ticket Ticket { get; set; } = null!;
    public ApplicationUser ChangedByUser { get; set; } = null!;
}
