using FixIt.Api.Entities;

namespace FixIt.Api.Interfaces;

public interface ICommentRepository
{
    Task<IList<Comment>> GetByTicketIdAsync(int ticketId, bool includeInternal, CancellationToken cancellationToken = default);
    Task<Comment?> GetByIdAsync(int commentId, CancellationToken cancellationToken = default);
    Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
