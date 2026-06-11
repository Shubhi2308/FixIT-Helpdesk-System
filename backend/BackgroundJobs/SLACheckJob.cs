using FixIt.Api.Interfaces;

namespace FixIt.Api.BackgroundJobs;

public class SLACheckJob
{
    private readonly ISLAService _slaService;
    private readonly ILogger<SLACheckJob> _logger;

    public SLACheckJob(ISLAService slaService, ILogger<SLACheckJob> logger)
    {
        _slaService = slaService;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("SLA check job started at {Time}", DateTime.UtcNow);

        try
        {
            var escalatedCount = await _slaService.ProcessSlaBreachesAsync();
            _logger.LogInformation("SLA check job completed. Escalated {Count} ticket(s).", escalatedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SLA check job failed.");
            throw;
        }
    }
}
