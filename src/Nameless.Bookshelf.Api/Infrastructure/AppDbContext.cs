using Microsoft.EntityFrameworkCore;
using Nameless.Bookshelf.Api.Entities;

namespace Nameless.Bookshelf.Api.Infrastructure;

public sealed class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Book>(entity => {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title)
                  .IsRequired()
                  .HasMaxLength(500);
            entity.Property(b => b.Author)
                  .HasMaxLength(300);
            entity.Property(b => b.CoverImageUrl)
                  .HasMaxLength(2048);
            entity.HasIndex(b => b.UserId);
        });
    }
}
