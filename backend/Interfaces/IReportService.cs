using FixIt.Api.DTOs.Reports;

namespace FixIt.Api.Interfaces;

public interface IReportService
{
    Task<DashboardKpiDto> GetDashboardKpisAsync(ReportFilterDto filter, CancellationToken cancellationToken = default);
    Task<TicketStatisticsDto> GetTicketStatisticsAsync(ReportFilterDto filter, CancellationToken cancellationToken = default);
    Task<IList<AgentPerformanceDto>> GetAgentPerformanceAsync(ReportFilterDto filter, CancellationToken cancellationToken = default);
}
