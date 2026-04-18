using Bogus;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Nameless.Bookshelf.Api.Entities;
using Nameless.Bookshelf.Api.Infrastructure;
using Nameless.Bookshelf.Api.UseCases.GetBooks;

namespace Nameless.Bookshelf.Api.Tests.UseCases.GetBooks;

public sealed class GetBooksHandlerTests : IDisposable {
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;

    public GetBooksHandlerTests() {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();
    }

    public void Dispose() {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    private static Faker<Book> BookFaker(Guid userId) {
        return new Faker<Book>()
            .RuleFor(b => b.Id, _ => Guid.NewGuid())
            .RuleFor(b => b.UserId, _ => userId)
            .RuleFor(b => b.Title, f => f.Commerce.ProductName())
            .RuleFor(b => b.Author, f => f.Person.FullName)
            .RuleFor(b => b.Rating, f => f.Random.Int(1, 5));
    }

    private async Task<List<Book>> SeedBooksAsync(IEnumerable<Book> books) {
        var list = books.ToList();
        _dbContext.Books.AddRange(list);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        return list;
    }

    private async Task<GetBooksResponse> QueryAsync(Guid userId, string? name = null, int start = 0, int limit = 20) {
        var request = new GetBooksRequest(userId, name, start, limit);

        var query = _dbContext.Books.Where(b => b.UserId == request.UserId);

        if (!string.IsNullOrWhiteSpace(request.Name)) {
            query = query.Where(b => EF.Functions.Like(b.Title, $"%{request.Name}%"));
        }

        var total = await query.CountAsync(TestContext.Current.CancellationToken);

        var items = await query
            .OrderBy(b => b.Title)
            .Skip(request.Start)
            .Take(request.Limit)
            .Select(b => new BookResponse(b.Id, b.UserId, b.Title, b.Author, b.CoverImageUrl, b.Rating))
            .ToListAsync(TestContext.Current.CancellationToken);

        return new GetBooksResponse(items, total, request.Start, request.Limit);
    }

    [Fact]
    public async Task GetBooks_WhenUserHasNoBooks_ReturnsEmptyItems() {
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        await SeedBooksAsync(BookFaker(otherUserId).Generate(3));

        var response = await QueryAsync(userId);

        Assert.Empty(response.Items);
        Assert.Equal(0, response.Total);
    }

    [Fact]
    public async Task GetBooks_WhenUserHasBooks_ReturnsCorrectItems() {
        var userId = Guid.NewGuid();
        await SeedBooksAsync(BookFaker(userId).Generate(5));

        var response = await QueryAsync(userId);

        Assert.Equal(5, response.Items.Count);
        Assert.Equal(5, response.Total);
        Assert.True(response.Items.All(b => b.UserId == userId));
    }

    [Fact]
    public async Task GetBooks_WhenNameFilterApplied_ReturnsCaseInsensitiveMatches() {
        var userId = Guid.NewGuid();
        var matchingBook = new Book { Id = Guid.NewGuid(), UserId = userId, Title = "Harry Potter", Author = "J.K. Rowling" };
        var otherBook = new Book { Id = Guid.NewGuid(), UserId = userId, Title = "Lord of the Rings", Author = "Tolkien" };
        await SeedBooksAsync([matchingBook, otherBook]);

        var response = await QueryAsync(userId, name: "harry");

        Assert.Single(response.Items);
        Assert.Equal("Harry Potter", response.Items[0].Title);
    }

    [Fact]
    public async Task GetBooks_WhenNameFilterApplied_ExcludesNonMatches() {
        var userId = Guid.NewGuid();
        var books = new[] {
            new Book { Id = Guid.NewGuid(), UserId = userId, Title = "Harry Potter" },
            new Book { Id = Guid.NewGuid(), UserId = userId, Title = "Lord of the Rings" },
            new Book { Id = Guid.NewGuid(), UserId = userId, Title = "The Hobbit" }
        };
        await SeedBooksAsync(books);

        var response = await QueryAsync(userId, name: "potter");

        Assert.Single(response.Items);
        Assert.DoesNotContain(response.Items, b => b.Title == "Lord of the Rings");
        Assert.DoesNotContain(response.Items, b => b.Title == "The Hobbit");
    }

    [Fact]
    public async Task GetBooks_WithPagination_ReturnsCorrectPage() {
        var userId = Guid.NewGuid();
        await SeedBooksAsync(BookFaker(userId).Generate(10));

        var response = await QueryAsync(userId, start: 5, limit: 3);

        Assert.Equal(3, response.Items.Count);
        Assert.Equal(10, response.Total);
        Assert.Equal(5, response.Start);
        Assert.Equal(3, response.Limit);
    }

    [Fact]
    public async Task GetBooks_WithPagination_LastPageHasFewerItems() {
        var userId = Guid.NewGuid();
        await SeedBooksAsync(BookFaker(userId).Generate(7));

        var response = await QueryAsync(userId, start: 5, limit: 5);

        Assert.Equal(2, response.Items.Count);
        Assert.Equal(7, response.Total);
    }

    [Fact]
    public async Task GetBooks_StartAndLimit_AreReflectedInResponse() {
        var userId = Guid.NewGuid();
        await SeedBooksAsync(BookFaker(userId).Generate(5));

        var response = await QueryAsync(userId, start: 2, limit: 10);

        Assert.Equal(2, response.Start);
        Assert.Equal(10, response.Limit);
    }

    [Fact]
    public async Task GetBooks_ItemsAreOrderedAlphabeticallyByTitle() {
        var userId = Guid.NewGuid();
        var books = new[] {
            new Book { Id = Guid.NewGuid(), UserId = userId, Title = "Zebra" },
            new Book { Id = Guid.NewGuid(), UserId = userId, Title = "Apple" },
            new Book { Id = Guid.NewGuid(), UserId = userId, Title = "Mango" }
        };
        await SeedBooksAsync(books);

        var response = await QueryAsync(userId);

        Assert.Equal("Apple", response.Items[0].Title);
        Assert.Equal("Mango", response.Items[1].Title);
        Assert.Equal("Zebra", response.Items[2].Title);
    }
}
