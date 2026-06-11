using FixIt.Api.DTOs.Tickets;

namespace FixIt.Api.Interfaces;

public interface ICategoryRepository
{
    Task<IList<CategoryResponseDto>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
