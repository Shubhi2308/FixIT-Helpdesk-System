using FixIt.Api.Data;
using FixIt.Api.Entities;
using FixIt.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FixIt.Api.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly ApplicationDbContext _context;

    public CommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IList<Comment>> GetByTicketIdAsync(int ticketId, bool includeInternal, CancellationToken cancellationToken = default)
    {
        var query = _context.Comments
            .Include(c => c.User)
            .Where(c => c.TicketId == ticketId);

        if (!includeInternal)
        {
            query = query.Where(c => !c.IsInternal);
        }

        return await query
            .OrderBy(c => c.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Comment?> GetByIdAsync(int commentId, CancellationToken cancellationToken = default)
    {
        return await _context.Comments
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.CommentId == commentId, cancellationToken);
    }

    public async Task<Comment> AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        await _context.Comments.AddAsync(comment, cancellationToken);
        return comment;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
