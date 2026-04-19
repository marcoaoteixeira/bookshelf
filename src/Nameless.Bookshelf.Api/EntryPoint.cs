using Nameless.Bookshelf.Api.Infrastructure;
using Nameless.Bookshelf.Api.UseCases.HelloWorld;
using Nameless.Bookshelf.Api.UseCases.GetBooks;
using Nameless.Bookshelf.Services;
using Scalar.AspNetCore;

namespace Nameless.Bookshelf.Api;

public static class EntryPoint {
    public static void Main(params string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddAuthorization();
        builder.Services.AddOpenApi();
        builder.Services.AddAppDbContext(builder.Configuration);
        builder.Services.AddGetBooksValidation();

        builder.RegisterAspireServices();

        var app = builder.Build();

        if (app.Environment.IsDevelopment()) {
            app.MapOpenApi();
            app.ApplyMigrations();
            app.SeedData();
        }

        app.MapScalarApiReference(opts =>
            opts.WithTitle("Bookshelf Scalar Dashboard")
                .WithTheme(ScalarTheme.BluePlanet)
                .WithDefaultHttpClient(ScalarTarget.Shell, ScalarClient.Curl)
        );

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapHealthChecksEndpoints();

        // --- API Endpoints
        app.MapGroup("/api")
           .MapHelloWorld()
           .MapGetBooks();
        // --- API Endpoints

        app.Run();
    }
}
