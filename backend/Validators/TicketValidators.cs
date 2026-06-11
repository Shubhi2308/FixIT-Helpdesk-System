using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Entities.Enums;
using FluentValidation;

namespace FixIt.Api.Validators;

public class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequestDto>
{
    private static readonly string[] ValidPriorities =
        Enum.GetNames(typeof(TicketPriority));

    public CreateTicketRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(4000).WithMessage("Description cannot exceed 4000 characters.");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("Priority is required.")
            .Must(p => ValidPriorities.Contains(p, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid priority. Valid values: Low, Medium, High, Critical.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("A valid category is required.");
    }
}

public class UpdateTicketStatusRequestValidator : AbstractValidator<UpdateTicketStatusRequestDto>
{
    private static readonly string[] ValidStatuses =
        Enum.GetNames(typeof(TicketStatus));

    public UpdateTicketStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required.")
            .Must(s => ValidStatuses.Contains(s, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid status.");
    }
}

public class AssignTicketRequestValidator : AbstractValidator<AssignTicketRequestDto>
{
    public AssignTicketRequestValidator()
    {
        RuleFor(x => x.AssignedToUserId)
            .NotEmpty().WithMessage("Assignee is required.");
    }
}
