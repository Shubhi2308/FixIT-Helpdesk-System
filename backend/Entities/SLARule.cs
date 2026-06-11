using FixIt.Api.Entities.Enums;

namespace FixIt.Api.Entities;

public class SLARule
{
    public int RuleId { get; set; }
    public TicketPriority Priority { get; set; }
    public int HoursToResolve { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
