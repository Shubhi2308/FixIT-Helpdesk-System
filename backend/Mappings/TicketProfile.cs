using AutoMapper;
using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Entities;
using FixIt.Api.Helpers;

namespace FixIt.Api.Mappings;

public class TicketProfile : Profile
{
    public TicketProfile()
    {
        CreateMap<Ticket, TicketResponseDto>()
            .ForMember(d => d.Priority, o => o.MapFrom(s => s.Priority.ToString()))
            .ForMember(d => d.Status, o => o.MapFrom(s => TicketStatusHelper.ToDisplayString(s.Status)))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.CategoryName))
            .ForMember(d => d.CreatedByName, o => o.MapFrom(s => s.CreatedByUser.FullName))
            .ForMember(d => d.AssignedToName, o => o.MapFrom(s => s.AssignedToUser != null ? s.AssignedToUser.FullName : null));

        CreateMap<Ticket, TicketDetailResponseDto>()
            .IncludeBase<Ticket, TicketResponseDto>()
            .ForMember(d => d.AuditHistory, o => o.Ignore());

        CreateMap<AuditLog, AuditLogResponseDto>()
            .ForMember(d => d.OldStatus, o => o.MapFrom(s => s.OldStatus.HasValue ? TicketStatusHelper.ToDisplayString(s.OldStatus.Value) : null))
            .ForMember(d => d.NewStatus, o => o.MapFrom(s => s.NewStatus.HasValue ? TicketStatusHelper.ToDisplayString(s.NewStatus.Value) : null))
            .ForMember(d => d.ChangedByName, o => o.MapFrom(s => s.ChangedByUser.FullName));
    }
}
