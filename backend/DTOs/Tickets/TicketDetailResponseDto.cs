namespace FixIt.Api.DTOs.Tickets;

public class TicketDetailResponseDto : TicketResponseDto
{
    public IList<AuditLogResponseDto> AuditHistory { get; set; } = new List<AuditLogResponseDto>();
}
