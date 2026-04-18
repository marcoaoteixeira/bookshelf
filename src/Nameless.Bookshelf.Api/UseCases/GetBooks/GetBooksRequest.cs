namespace Nameless.Bookshelf.Api.UseCases.GetBooks;

public sealed record GetBooksRequest(
    Guid UserId,
    string? Name,
    int Start,
    int Limit
);
