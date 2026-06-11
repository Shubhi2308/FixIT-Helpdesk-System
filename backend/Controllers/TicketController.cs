using System.Security.Claims;
using FixIt.Api.DTOs.Auth;
using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixIt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AppPolicies.EmployeePolicy)]
public class TicketController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequestDto request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _ticketService.CreateTicketAsync(request, userId, cancellationToken);
        return CreatedAtAction(nameof(GetTicketById), new { id = result.TicketId },
            ApiResponse<TicketResponseDto>.Ok(result, "Ticket created successfully."));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTicketById(int id, CancellationToken cancellationToken)
    {
        var result = await _ticketService.GetTicketByIdAsync(id, GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse<TicketDetailResponseDto>.Ok(result));
    }

    [HttpGet]
    public async Task<IActionResult> GetTickets([FromQuery] TicketFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _ticketService.GetTicketsAsync(filter, GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse<PagedResult<TicketResponseDto>>.Ok(result));
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Policy = AppPolicies.AgentPolicy)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _ticketService.UpdateStatusAsync(id, request, GetUserId(), cancellationToken);
        return Ok(ApiResponse<TicketResponseDto>.Ok(result, "Status updated successfully."));
    }

    [HttpPut("{id:int}/assign")]
    [Authorize(Policy = AppPolicies.AgentPolicy)]
    public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _ticketService.AssignTicketAsync(id, request, GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse<TicketResponseDto>.Ok(result, "Ticket assigned successfully."));
    }

    [HttpPut("{id:int}/close")]
    [Authorize(Policy = AppPolicies.AgentPolicy)]
    public async Task<IActionResult> CloseTicket(int id, CancellationToken cancellationToken)
    {
        var result = await _ticketService.CloseTicketAsync(id, GetUserId(), cancellationToken);
        return Ok(ApiResponse<TicketResponseDto>.Ok(result, "Ticket closed successfully."));
    }

    [HttpGet("breached")]
    [Authorize(Policy = AppPolicies.AgentPolicy)]
    public async Task<IActionResult> GetBreachedTickets(CancellationToken cancellationToken)
    {
        var result = await _ticketService.GetBreachedTicketsAsync(GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse<IList<TicketResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}/audit-history")]
    public async Task<IActionResult> GetAuditHistory(int id, CancellationToken cancellationToken)
    {
        var result = await _ticketService.GetAuditHistoryAsync(id, GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse<IList<AuditLogResponseDto>>.Ok(result));
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User not authenticated.");

    private IList<string> GetUserRoles() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
