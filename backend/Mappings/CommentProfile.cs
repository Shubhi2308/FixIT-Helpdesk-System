using AutoMapper;
using FixIt.Api.DTOs.Comments;
using FixIt.Api.DTOs.Notifications;
using FixIt.Api.Entities;

namespace FixIt.Api.Mappings;

public class CommentProfile : Profile
{
    public CommentProfile()
    {
        CreateMap<Comment, CommentResponseDto>()
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.User.FullName));
    }
}

public class NotificationProfile : Profile
{
    public NotificationProfile()
    {
        CreateMap<Notification, NotificationResponseDto>();
    }
}
