namespace FixIt.Api.DTOs.Tickets;

public class CreateTicketRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public int CategoryId { get; set; }
}
