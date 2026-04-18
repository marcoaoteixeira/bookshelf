using FluentValidation;

namespace Nameless.Bookshelf.Api.UseCases.GetBooks;

public sealed class GetBooksRequestValidator : AbstractValidator<GetBooksRequest> {
    public GetBooksRequestValidator() {
        RuleFor(r => r.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.");

        RuleFor(r => r.Start)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Start must be greater than or equal to 0.");

        RuleFor(r => r.Limit)
            .InclusiveBetween(1, 100)
            .WithMessage("Limit must be between 1 and 100.");
    }
}
