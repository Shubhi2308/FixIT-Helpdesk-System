using System.Security.Claims;
using FixIt.Api.DTOs.Attachments;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixIt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AppPolicies.EmployeePolicy)]
public class AttachmentController : ControllerBase
{
    private readonly IAttachmentService _attachmentService;

    public AttachmentController(IAttachmentService attachmentService)
    {
        _attachmentService = attachmentService;
    }

    [HttpPost("ticket/{ticketId:int}")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload(int ticketId, IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(ApiResponse.Fail("No file provided."));
        }

        var result = await _attachmentService.UploadAsync(ticketId, file, GetUserId(), GetUserRoles(), cancellationToken);
        return Created(string.Empty, ApiResponse<AttachmentResponseDto>.Ok(result, "File uploaded successfully."));
    }

    [HttpGet("ticket/{ticketId:int}")]
    public async Task<IActionResult> GetByTicket(int ticketId, CancellationToken cancellationToken)
    {
        var result = await _attachmentService.GetByTicketIdAsync(ticketId, GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse<IList<AttachmentResponseDto>>.Ok(result));
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id, CancellationToken cancellationToken)
    {
        var (stream, contentType, fileName) = await _attachmentService.DownloadAsync(id, GetUserId(), GetUserRoles(), cancellationToken);
        return File(stream, contentType, fileName);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _attachmentService.DeleteAsync(id, GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse.Ok("Attachment deleted successfully."));
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User not authenticated.");

    private IList<string> GetUserRoles() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
