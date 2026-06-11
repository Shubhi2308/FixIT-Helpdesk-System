using FixIt.Api.DTOs.Reports;

namespace FixIt.Api.Interfaces;

public interface IReportRepository
{
    Task<DashboardKpiDto> GetDashboardKpisAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<TicketStatisticsDto> GetTicketStatisticsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<IList<AgentPerformanceDto>> GetAgentPerformanceAsync(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
}
