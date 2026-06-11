namespace FixIt.Api.DTOs.Tickets;

public class AuditLogResponseDto
{
    public int LogId { get; set; }
    public int TicketId { get; set; }
    public string? OldStatus { get; set; }
    public string? NewStatus { get; set; }
    public string? Action { get; set; }
    public string? Details { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public string ChangedByName { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}
