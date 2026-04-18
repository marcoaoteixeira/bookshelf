namespace Nameless.Bookshelf.Api.UseCases.GetBooks;

public sealed record GetBooksParameters(
    Guid UserId,
    string? Name,
    int? Start,
    int? Limit
);
