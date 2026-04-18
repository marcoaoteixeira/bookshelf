namespace Nameless.Bookshelf.Api.UseCases.GetBooks;

public sealed record GetBooksResponse(
    IReadOnlyList<BookResponse> Items,
    int Total,
    int Start,
    int Limit
);
