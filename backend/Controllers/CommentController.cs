using System.Security.Claims;
using FixIt.Api.DTOs.Comments;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixIt.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AppPolicies.EmployeePolicy)]
public class CommentController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost]
    public async Task<IActionResult> AddComment([FromBody] CreateCommentRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _commentService.AddCommentAsync(request, GetUserId(), GetUserRoles(), cancellationToken);
        return Created(string.Empty, ApiResponse<CommentResponseDto>.Ok(result, "Comment added successfully."));
    }

    [HttpGet("ticket/{ticketId:int}")]
    public async Task<IActionResult> GetComments(int ticketId, CancellationToken cancellationToken)
    {
        var result = await _commentService.GetCommentsAsync(ticketId, GetUserId(), GetUserRoles(), cancellationToken);
        return Ok(ApiResponse<IList<CommentResponseDto>>.Ok(result));
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User not authenticated.");

    private IList<string> GetUserRoles() =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
}
