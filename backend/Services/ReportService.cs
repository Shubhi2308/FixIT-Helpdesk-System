using FixIt.Api.DTOs.Reports;
using FixIt.Api.Interfaces;

namespace FixIt.Api.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;
    private readonly ILogger<ReportService> _logger;

    public ReportService(IReportRepository reportRepository, ILogger<ReportService> logger)
    {
        _reportRepository = reportRepository;
        _logger = logger;
    }

    public async Task<DashboardKpiDto> GetDashboardKpisAsync(
        ReportFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var (from, to) = ResolveDateRange(filter);
        _logger.LogDebug("Fetching dashboard KPIs from {From} to {To}", from, to);
        return await _reportRepository.GetDashboardKpisAsync(from, to, cancellationToken);
    }

    public async Task<TicketStatisticsDto> GetTicketStatisticsAsync(
        ReportFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var (from, to) = ResolveDateRange(filter);
        return await _reportRepository.GetTicketStatisticsAsync(from, to, cancellationToken);
    }

    public async Task<IList<AgentPerformanceDto>> GetAgentPerformanceAsync(
        ReportFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var (from, to) = ResolveDateRange(filter);
        return await _reportRepository.GetAgentPerformanceAsync(from, to, cancellationToken);
    }

    private static (DateTime From, DateTime To) ResolveDateRange(ReportFilterDto filter)
    {
        var to = filter.ToDate ?? DateTime.UtcNow;
        var from = filter.FromDate ?? to.AddDays(-Math.Clamp(filter.Days, 1, 365));
        return (from, to);
    }
}
