namespace FixIt.Api.Interfaces;

public interface ISLAService
{
    Task<int> ProcessSlaBreachesAsync(CancellationToken cancellationToken = default);
    Task EscalateTicketAsync(Entities.Ticket ticket, CancellationToken cancellationToken = default);
}
