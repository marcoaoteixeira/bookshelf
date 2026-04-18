using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Nameless.Bookshelf.Api.Infrastructure;

namespace Nameless.Bookshelf.Api.UseCases.GetBooks;

public static class GetBooksEndpoint {
    extension(IEndpointRouteBuilder self) {
        public IEndpointRouteBuilder MapGetBooks() {
            self.MapGet("/books", HandleAsync)
                .WithName("GetBooks")
                .WithTags("Books")
                .WithSummary("Get books owned by a user")
                .Produces<GetBooksResponse>()
                .ProducesValidationProblem();
            return self;
        }
    }

    private static async Task<Results<Ok<GetBooksResponse>, ValidationProblem>> HandleAsync(
        [AsParameters] GetBooksParameters parameters,
        AppDbContext dbContext,
        IValidator<GetBooksRequest> validator,
        CancellationToken cancellationToken) {

        var request = new GetBooksRequest(
            parameters.UserId,
            parameters.Name,
            parameters.Start ?? 0,
            parameters.Limit ?? 20
        );

        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );
            return TypedResults.ValidationProblem(errors);
        }

        var query = dbContext.Books
            .Where(b => b.UserId == request.UserId);

        if (!string.IsNullOrWhiteSpace(request.Name)) {
            query = query.Where(b => EF.Functions.Like(b.Title, $"%{request.Name}%"));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(b => b.Title)
            .Skip(request.Start)
            .Take(request.Limit)
            .Select(b => new BookResponse(b.Id, b.UserId, b.Title, b.Author, b.CoverImageUrl, b.Rating))
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(new GetBooksResponse(items, total, request.Start, request.Limit));
    }
}
