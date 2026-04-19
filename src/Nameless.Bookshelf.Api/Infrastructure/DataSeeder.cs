using Nameless.Bookshelf.Api.Entities;

namespace Nameless.Bookshelf.Api.Infrastructure;

internal static class DataSeeder {
    internal static readonly Guid DemoUserId = new("00000000-0000-0000-0000-000000000001");

    internal static void Seed(AppDbContext db) {
        if (db.Books.Any(b => b.UserId == DemoUserId)) {
            return;
        }

        db.Books.AddRange(
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "The Name of the Wind", Author = "Patrick Rothfuss", Rating = 5 },
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "Dune", Author = "Frank Herbert", Rating = 5 },
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "Atomic Habits", Author = "James Clear", Rating = 4 },
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "1984", Author = "George Orwell", Rating = 5 },
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "To Kill a Mockingbird", Author = "Harper Lee", Rating = 4 },
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "The Alchemist", Author = "Paulo Coelho", Rating = 4 },
            new Book { Id = Guid.NewGuid(), UserId = DemoUserId, Title = "The Snowman", Author = "Jo Nesbø" }
        );

        db.SaveChanges();
    }
}
