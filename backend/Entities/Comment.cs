namespace FixIt.Api.Entities;

public class Comment
{
    public int CommentId { get; set; }
    public int TicketId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsInternal { get; set; }

    public Ticket Ticket { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
