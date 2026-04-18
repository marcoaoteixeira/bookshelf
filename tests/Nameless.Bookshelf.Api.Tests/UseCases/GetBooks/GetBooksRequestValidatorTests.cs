using Nameless.Bookshelf.Api.UseCases.GetBooks;

namespace Nameless.Bookshelf.Api.Tests.UseCases.GetBooks;

public sealed class GetBooksRequestValidatorTests {
    private readonly GetBooksRequestValidator _validator = new();

    [Fact]
    public async Task Validate_WhenUserIdIsEmpty_ReturnsInvalid() {
        var request = new GetBooksRequest(Guid.Empty, null, 0, 20);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetBooksRequest.UserId));
    }

    [Fact]
    public async Task Validate_WhenStartIsNegative_ReturnsInvalid() {
        var request = new GetBooksRequest(Guid.NewGuid(), null, -1, 20);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetBooksRequest.Start));
    }

    [Fact]
    public async Task Validate_WhenLimitIsZero_ReturnsInvalid() {
        var request = new GetBooksRequest(Guid.NewGuid(), null, 0, 0);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetBooksRequest.Limit));
    }

    [Fact]
    public async Task Validate_WhenLimitExceeds100_ReturnsInvalid() {
        var request = new GetBooksRequest(Guid.NewGuid(), null, 0, 101);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetBooksRequest.Limit));
    }

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ReturnsValid() {
        var request = new GetBooksRequest(Guid.NewGuid(), null, 0, 20);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenLimitIs1_ReturnsValid() {
        var request = new GetBooksRequest(Guid.NewGuid(), null, 0, 1);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenLimitIs100_ReturnsValid() {
        var request = new GetBooksRequest(Guid.NewGuid(), null, 0, 100);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenStartIsZero_ReturnsValid() {
        var request = new GetBooksRequest(Guid.NewGuid(), null, 0, 20);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }
}
