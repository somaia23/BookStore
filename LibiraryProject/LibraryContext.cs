using LibiraryProject.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace LibiraryProject
{
    public class LibraryContext : IdentityDbContext
    {
        public LibraryContext(DbContextOptions options)
           : base(options) { }

        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<BookCategory> BookCategories => Set<BookCategory>();
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder model)
        {
            base.OnModelCreating(model);
            // Add this to configure the one-to-many relationship

            // Author (1) -> Books (*)
            model.Entity<Book>()
                 .HasOne(b => b.Author)
                 .WithMany(a => a.Books)
                 .HasForeignKey(b => b.AuthorId)
                 .OnDelete(DeleteBehavior.Restrict);

            // Book <-> Category (Many-to-Many) via BookCategory 
            model.Entity<BookCategory>()
                 .HasKey(bc => new { bc.BookId, bc.CategoryId });

            model.Entity<BookCategory>()
                 .HasOne(bc => bc.Book)
                 .WithMany(b => b.BookCategories)
                 .HasForeignKey(bc => bc.BookId);

            model.Entity<BookCategory>()
                 .HasOne(bc => bc.Category)
                 .WithMany(c => c.BookCategories)
                 .HasForeignKey(bc => bc.CategoryId);

            // Seeding
            model.Entity<Author>().HasData(
               new Author { Id = 1, Name = "Ahmed Khaled Tawfik" },
               new Author { Id = 2, Name = "Naguib Mahfouz" }
           );

            model.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Utopia", PublishedYear = 2008, AuthorId = 1 },
                new Book { Id = 2, Title = "Ma Waraa Al Tabiaa", PublishedYear = 1993, AuthorId = 1 },
                new Book { Id = 3, Title = "Awlad Haretna", PublishedYear = 1959, AuthorId = 2 }
            );
            model.Entity<Book>()
            .Property(b => b.Price)
               .HasColumnType("decimal(18,2)")
               .HasDefaultValue(0);
            model.Entity<OrderItem>()
           .HasOne(oi => oi.Order)
           .WithMany(o => o.Items)
           .HasForeignKey(oi => oi.OrderId);

            // ✅ تكوين العلاقة بين OrderItem و Book
            model.Entity<OrderItem>()
                .HasOne(oi => oi.Book)
                .WithMany()
                .HasForeignKey(oi => oi.BookId);

        }
    }
}