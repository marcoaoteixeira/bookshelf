using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Nameless.Bookshelf.Api.UseCases.GetBooks;

namespace Nameless.Bookshelf.Api.Infrastructure;

public static class AppDbContextExtensions {
    extension(IServiceCollection self) {
        public IServiceCollection AddAppDbContext(IConfiguration configuration) {
            var connectionString = configuration.GetConnectionString("BookshelfDb")
                ?? "Data Source=bookshelf.db";

            self.AddDbContext<AppDbContext>(opts =>
                opts.UseSqlite(connectionString)
            );

            return self;
        }

        public IServiceCollection AddGetBooksValidation() {
            self.AddScoped<IValidator<GetBooksRequest>, GetBooksRequestValidator>();
            return self;
        }
    }

    extension(WebApplication self) {
        public WebApplication ApplyMigrations() {
            using var scope = self.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
            return self;
        }

        public WebApplication SeedData() {
            using var scope = self.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            DataSeeder.Seed(db);
            return self;
        }
    }
}
