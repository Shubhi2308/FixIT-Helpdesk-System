using FixIt.Api.DTOs.Comments;
using FluentValidation;

namespace FixIt.Api.Validators;

public class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequestDto>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0).WithMessage("A valid ticket ID is required.");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Comment message is required.")
            .MaximumLength(2000).WithMessage("Comment cannot exceed 2000 characters.");
    }
}
