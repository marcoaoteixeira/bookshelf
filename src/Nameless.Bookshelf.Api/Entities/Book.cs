namespace Nameless.Bookshelf.Api.Entities;

public sealed class Book {
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? CoverImageUrl { get; set; }
    public int? Rating { get; set; }
}
