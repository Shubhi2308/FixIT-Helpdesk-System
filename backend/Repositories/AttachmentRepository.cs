using FixIt.Api.Data;
using FixIt.Api.Entities;
using FixIt.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FixIt.Api.Repositories;

public class AttachmentRepository : IAttachmentRepository
{
    private readonly ApplicationDbContext _context;

    public AttachmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Attachment?> GetByIdAsync(int attachmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Attachments
            .Include(a => a.UploadedByUser)
            .Include(a => a.Ticket)
            .FirstOrDefaultAsync(a => a.AttachmentId == attachmentId, cancellationToken);
    }

    public async Task<IList<Attachment>> GetByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        return await _context.Attachments
            .Include(a => a.UploadedByUser)
            .Where(a => a.TicketId == ticketId)
            .OrderByDescending(a => a.UploadedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Attachment> AddAsync(Attachment attachment, CancellationToken cancellationToken = default)
    {
        await _context.Attachments.AddAsync(attachment, cancellationToken);
        return attachment;
    }

    public Task DeleteAsync(Attachment attachment, CancellationToken cancellationToken = default)
    {
        _context.Attachments.Remove(attachment);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
