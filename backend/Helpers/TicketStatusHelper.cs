using FixIt.Api.Entities.Enums;

namespace FixIt.Api.Helpers;

public static class TicketStatusHelper
{
    private static readonly Dictionary<TicketStatus, TicketStatus[]> ValidTransitions = new()
    {
        [TicketStatus.Open] = [TicketStatus.InProgress],
        [TicketStatus.InProgress] = [TicketStatus.Pending, TicketStatus.Resolved],
        [TicketStatus.Pending] = [TicketStatus.InProgress, TicketStatus.Resolved],
        [TicketStatus.Resolved] = [TicketStatus.Closed, TicketStatus.InProgress],
        [TicketStatus.Closed] = []
    };

    public static bool CanTransition(TicketStatus from, TicketStatus to)
    {
        return ValidTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);
    }

    public static string ToDisplayString(TicketStatus status) => status switch
    {
        TicketStatus.Open => "Open",
        TicketStatus.InProgress => "InProgress",
        TicketStatus.Pending => "Pending",
        TicketStatus.Resolved => "Resolved",
        TicketStatus.Closed => "Closed",
        _ => status.ToString()
    };

    public static TicketStatus ParseStatus(string status)
    {
        if (!Enum.TryParse<TicketStatus>(status, true, out var parsed))
        {
            throw new ArgumentException($"Invalid ticket status: {status}");
        }
        return parsed;
    }

    public static TicketPriority ParsePriority(string priority)
    {
        if (!Enum.TryParse<TicketPriority>(priority, true, out var parsed))
        {
            throw new ArgumentException($"Invalid ticket priority: {priority}");
        }
        return parsed;
    }
}
