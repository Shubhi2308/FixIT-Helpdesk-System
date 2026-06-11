using AutoMapper;
using FixIt.Api.DTOs.Attachments;
using FixIt.Api.Entities;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FixIt.Api.Services;

public class AttachmentService : IAttachmentService
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly IMapper _mapper;
    private readonly FileUploadSettings _settings;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AttachmentService> _logger;

    public AttachmentService(
        IAttachmentRepository attachmentRepository,
        ITicketRepository ticketRepository,
        IMapper mapper,
        IOptions<FileUploadSettings> settings,
        IWebHostEnvironment environment,
        ILogger<AttachmentService> logger)
    {
        _attachmentRepository = attachmentRepository;
        _ticketRepository = ticketRepository;
        _mapper = mapper;
        _settings = settings.Value;
        _environment = environment;
        _logger = logger;
    }

    public async Task<AttachmentResponseDto> UploadAsync(
        int ticketId,
        IFormFile file,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken: cancellationToken);
        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        EnsureCanAccess(ticket, userId, roles);

        if (ticket.Status == Entities.Enums.TicketStatus.Closed)
        {
            throw new InvalidOperationException("Cannot upload attachments to a closed ticket.");
        }

        ValidateFile(file);

        var uploadRoot = Path.Combine(_environment.ContentRootPath, _settings.UploadPath, ticketId.ToString());
        Directory.CreateDirectory(uploadRoot);

        var safeFileName = Path.GetFileName(file.FileName);
        var storedFileName = $"{Guid.NewGuid():N}_{safeFileName}";
        var fullPath = Path.Combine(uploadRoot, storedFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var relativePath = Path.Combine(_settings.UploadPath, ticketId.ToString(), storedFileName)
            .Replace('\\', '/');

        var attachment = new Attachment
        {
            TicketId = ticketId,
            FileName = safeFileName,
            FilePath = relativePath,
            ContentType = file.ContentType,
            FileSizeBytes = file.Length,
            UploadedByUserId = userId,
            UploadedAt = DateTime.UtcNow
        };

        await _attachmentRepository.AddAsync(attachment, cancellationToken);
        await _attachmentRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Attachment uploaded for ticket {TicketId}: {FileName}", ticketId, safeFileName);

        var saved = await _attachmentRepository.GetByIdAsync(attachment.AttachmentId, cancellationToken);
        return MapToResponse(saved!);
    }

    public async Task<IList<AttachmentResponseDto>> GetByTicketIdAsync(
        int ticketId,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken: cancellationToken);
        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        EnsureCanAccess(ticket, userId, roles);

        var attachments = await _attachmentRepository.GetByTicketIdAsync(ticketId, cancellationToken);
        return attachments.Select(MapToResponse).ToList();
    }

    public async Task<(Stream FileStream, string ContentType, string FileName)> DownloadAsync(
        int attachmentId,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(attachmentId, cancellationToken);
        if (attachment == null)
        {
            throw new KeyNotFoundException("Attachment not found.");
        }

        EnsureCanAccess(attachment.Ticket, userId, roles);

        var fullPath = Path.Combine(_environment.ContentRootPath, attachment.FilePath.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("File not found on server.");
        }

        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return (stream, attachment.ContentType, attachment.FileName);
    }

    public async Task DeleteAsync(
        int attachmentId,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(attachmentId, cancellationToken);
        if (attachment == null)
        {
            throw new KeyNotFoundException("Attachment not found.");
        }

        EnsureCanAccess(attachment.Ticket, userId, roles);

        if (attachment.Ticket.Status == Entities.Enums.TicketStatus.Closed)
        {
            throw new InvalidOperationException("Cannot delete attachments from a closed ticket.");
        }

        var fullPath = Path.Combine(_environment.ContentRootPath, attachment.FilePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        await _attachmentRepository.DeleteAsync(attachment, cancellationToken);
        await _attachmentRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Attachment {AttachmentId} deleted from ticket {TicketId} by {UserId}",
            attachmentId,
            attachment.TicketId,
            userId);
    }

    private void ValidateFile(IFormFile file)
    {
        if (file.Length == 0)
        {
            throw new ArgumentException("File is empty.");
        }

        if (file.Length > _settings.MaxFileSizeBytes)
        {
            throw new ArgumentException($"File exceeds maximum size of {_settings.MaxFileSizeBytes / 1_048_576} MB.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_settings.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"File type '{extension}' is not allowed.");
        }
    }

    private static void EnsureCanAccess(Ticket ticket, string userId, IList<string> roles)
    {
        var isEmployeeOnly = roles.Contains(AppRoles.Employee) &&
                             !roles.Contains(AppRoles.Agent) &&
                             !roles.Contains(AppRoles.Supervisor);

        if (isEmployeeOnly && ticket.CreatedByUserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have access to this ticket.");
        }
    }

    private AttachmentResponseDto MapToResponse(Attachment attachment)
    {
        var dto = _mapper.Map<AttachmentResponseDto>(attachment);
        dto.UploadedByName = attachment.UploadedByUser?.FullName ?? string.Empty;
        dto.DownloadUrl = $"/api/attachment/{attachment.AttachmentId}/download";
        return dto;
    }
}
