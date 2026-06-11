using FixIt.Api.Data;
using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FixIt.Api.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IList<CategoryResponseDto>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName)
            .Select(c => new CategoryResponseDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description
            })
            .ToListAsync(cancellationToken);
    }
}
