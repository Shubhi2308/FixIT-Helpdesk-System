using FixIt.Api.DTOs.Reports;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixIt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AppPolicies.AgentPolicy)]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("dashboard-kpis")]
    public async Task<IActionResult> GetDashboardKpis([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _reportService.GetDashboardKpisAsync(filter, cancellationToken);
        return Ok(ApiResponse<DashboardKpiDto>.Ok(result));
    }

    [HttpGet("ticket-statistics")]
    public async Task<IActionResult> GetTicketStatistics([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _reportService.GetTicketStatisticsAsync(filter, cancellationToken);
        return Ok(ApiResponse<TicketStatisticsDto>.Ok(result));
    }

    [HttpGet("agent-performance")]
    [Authorize(Policy = AppPolicies.SupervisorPolicy)]
    public async Task<IActionResult> GetAgentPerformance([FromQuery] ReportFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _reportService.GetAgentPerformanceAsync(filter, cancellationToken);
        return Ok(ApiResponse<IList<AgentPerformanceDto>>.Ok(result));
    }
}
