using FixIt.Api.Entities;

namespace FixIt.Api.Interfaces;

public interface IAttachmentRepository
{
    Task<Attachment?> GetByIdAsync(int attachmentId, CancellationToken cancellationToken = default);
    Task<IList<Attachment>> GetByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default);
    Task<Attachment> AddAsync(Attachment attachment, CancellationToken cancellationToken = default);
    Task DeleteAsync(Attachment attachment, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
