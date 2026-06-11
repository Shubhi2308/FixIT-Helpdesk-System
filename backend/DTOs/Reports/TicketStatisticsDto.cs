namespace FixIt.Api.DTOs.Reports;

public class DailyTicketStatDto
{
    public string Date { get; set; } = string.Empty;
    public int Created { get; set; }
    public int Resolved { get; set; }
}

public class CategoryStatDto
{
    public string CategoryName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class StatusStatDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class PriorityStatDto
{
    public string Priority { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class AvgResolutionStatDto
{
    public string Priority { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int TotalResolved { get; set; }
    public double AvgResolutionHours { get; set; }
}

public class TicketStatisticsDto
{
    public IList<DailyTicketStatDto> TicketsPerDay { get; set; } = new List<DailyTicketStatDto>();
    public IList<CategoryStatDto> TicketsByCategory { get; set; } = new List<CategoryStatDto>();
    public IList<StatusStatDto> TicketsByStatus { get; set; } = new List<StatusStatDto>();
    public IList<PriorityStatDto> TicketsByPriority { get; set; } = new List<PriorityStatDto>();
    public IList<AvgResolutionStatDto> AvgResolutionTime { get; set; } = new List<AvgResolutionStatDto>();
}
