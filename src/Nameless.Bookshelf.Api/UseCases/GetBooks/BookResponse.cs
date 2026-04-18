namespace Nameless.Bookshelf.Api.UseCases.GetBooks;

public sealed record BookResponse(
    Guid Id,
    Guid UserId,
    string Title,
    string? Author,
    string? CoverImageUrl,
    int? Rating
);
