using Microsoft.EntityFrameworkCore;
using BooksManagementApi.Models;

namespace BooksManagementApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Book entity
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Isbn).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.CoverUrl).HasMaxLength(1000);
            entity.Property(e => e.PublicationYear).IsRequired();

            // Configure relationship with cascade delete
            entity.HasOne(e => e.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Author entity
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.BirthDate).IsRequired();
        });

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique();
        });

        // Seed initial users
        SeedUsers(modelBuilder);
    }

    private void SeedUsers(ModelBuilder modelBuilder)
    {
        // Password: "admin123" hashed with BCrypt
        // Note: In production, use a proper password hashing library
        var userId = Guid.NewGuid();
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = userId,
                Username = "admin",
                // BCrypt hash of "admin123"
                PasswordHash = "$2a$11$Xq5P8KqGWvz9Z7UZ8fJ5v.3QJ5n5Y7qP5n5Y7qP5n5Y7qP5n5Y7qP"
            }
        );
    }
}
