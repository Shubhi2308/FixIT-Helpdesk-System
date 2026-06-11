using FixIt.Api.DTOs.Comments;

namespace FixIt.Api.Interfaces;

public interface ICommentService
{
    Task<CommentResponseDto> AddCommentAsync(CreateCommentRequestDto request, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task<IList<CommentResponseDto>> GetCommentsAsync(int ticketId, string userId, IList<string> roles, CancellationToken cancellationToken = default);
}
