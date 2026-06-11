namespace FixIt.Api.DTOs.Tickets;

public class TicketFilterDto
{
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public int? CategoryId { get; set; }
    public string? AssignedToUserId { get; set; }
    public string? Search { get; set; }
    public bool? Escalated { get; set; }
    public string SortBy { get; set; } = "createdAt";
    public string SortDirection { get; set; } = "desc";
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
