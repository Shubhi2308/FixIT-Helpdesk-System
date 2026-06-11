namespace FixIt.Api.DTOs.Reports;

public class DashboardKpiDto
{
    public int TotalTickets { get; set; }
    public int OpenTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int PendingTickets { get; set; }
    public int ResolvedTickets { get; set; }
    public int ClosedTickets { get; set; }
    public int EscalatedTickets { get; set; }
    public int TicketsCreatedToday { get; set; }
    public int TicketsResolvedToday { get; set; }
    public double SlaBreachPercentage { get; set; }
    public double AverageResolutionHours { get; set; }
}
