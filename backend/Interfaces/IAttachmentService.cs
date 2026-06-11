using FixIt.Api.DTOs.Attachments;
using Microsoft.AspNetCore.Http;

namespace FixIt.Api.Interfaces;

public interface IAttachmentService
{
    Task<AttachmentResponseDto> UploadAsync(int ticketId, IFormFile file, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task<IList<AttachmentResponseDto>> GetByTicketIdAsync(int ticketId, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task<(Stream FileStream, string ContentType, string FileName)> DownloadAsync(int attachmentId, string userId, IList<string> roles, CancellationToken cancellationToken = default);
    Task DeleteAsync(int attachmentId, string userId, IList<string> roles, CancellationToken cancellationToken = default);
}
