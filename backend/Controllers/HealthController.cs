using FixIt.Api.Data;
using FixIt.Api.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace FixIt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HealthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var canConnect = await _context.Database.CanConnectAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new
        {
            status = canConnect ? "Healthy" : "Unhealthy",
            service = "FixIt.Api",
            timestamp = DateTime.UtcNow,
            database = canConnect ? "Connected" : "Disconnected"
        }));
    }
}
