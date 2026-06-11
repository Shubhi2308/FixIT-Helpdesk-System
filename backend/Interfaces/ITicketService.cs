using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Helpers;

namespace FixIt.Api.Interfaces;

public interface ITicketService
{
    Task<TicketResponseDto> CreateTicketAsync(CreateTicketRequestDto request, string userId, CancellationToken cancellationToken = default);
    Task<TicketDetailResponseDto> GetTicketByIdAsync(int ticketId, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task<PagedResult<TicketResponseDto>> GetTicketsAsync(TicketFilterDto filter, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task<TicketResponseDto> UpdateStatusAsync(int ticketId, UpdateTicketStatusRequestDto request, string userId, CancellationToken cancellationToken = default);
    Task<TicketResponseDto> AssignTicketAsync(int ticketId, AssignTicketRequestDto request, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task<TicketResponseDto> CloseTicketAsync(int ticketId, string userId, CancellationToken cancellationToken = default);
    Task<IList<AuditLogResponseDto>> GetAuditHistoryAsync(int ticketId, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task<IList<TicketResponseDto>> GetBreachedTicketsAsync(string userId, IList<string> roles, CancellationToken cancellationToken = default);
}
