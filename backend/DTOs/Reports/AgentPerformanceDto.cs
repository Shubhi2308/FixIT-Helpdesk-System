namespace FixIt.Api.DTOs.Reports;

public class AgentPerformanceDto
{
    public string AgentId { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int TotalAssigned { get; set; }
    public int TotalResolved { get; set; }
    public int TotalEscalated { get; set; }
    public double? AvgResolutionHours { get; set; }
    public double ResolutionRate { get; set; }
}
