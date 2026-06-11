using AutoMapper;
using FixIt.Api.DTOs.Attachments;
using FixIt.Api.Entities;

namespace FixIt.Api.Mappings;

public class AttachmentProfile : Profile
{
    public AttachmentProfile()
    {
        CreateMap<Attachment, AttachmentResponseDto>()
            .ForMember(d => d.UploadedByName, o => o.MapFrom(s => s.UploadedByUser.FullName))
            .ForMember(d => d.DownloadUrl, o => o.Ignore());
    }
}
