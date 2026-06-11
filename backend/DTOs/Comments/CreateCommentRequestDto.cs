namespace FixIt.Api.DTOs.Comments;

public class CreateCommentRequestDto
{
    public int TicketId { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
}
