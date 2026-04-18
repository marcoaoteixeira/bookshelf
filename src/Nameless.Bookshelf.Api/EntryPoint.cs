using Nameless.Bookshelf.Api.UseCases.HelloWorld;
using Nameless.Bookshelf.Services;
using Scalar.AspNetCore;

namespace Nameless.Bookshelf.Api;

public static class EntryPoint {
    public static void Main(params string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.RegisterAspireServices();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment()) {
            app.MapOpenApi();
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
           .MapHelloWorld();
        // --- API Endpoints

        app.Run();
    }
}
