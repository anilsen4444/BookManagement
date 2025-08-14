using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Book_LibraryManagment.Context;
using Book_LibraryManagment.Models;

namespace Book_LibraryManagment.SeedData
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(MyContext db)
        {
            await db.Database.MigrateAsync();

            if (await db.Books.AnyAsync()) return;

            db.Books.AddRange(
                new BookModel
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    ISBN = "9780743273565",
                    PublishedDate = new DateTime(1925, 4, 10),
                    PageCount = 218,
                    Genre = "Classic Literature",
                    CreatedAt = DateTime.UtcNow
                },
                new BookModel
                {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    ISBN = "9780061120084",
                    PublishedDate = new DateTime(1960, 7, 11),
                    PageCount = 281,
                    Genre = "Fiction",
                    CreatedAt = DateTime.UtcNow
                },
                new BookModel
                {
                    Title = "1984",
                    Author = "George Orwell",
                    ISBN = "9780451524935",
                    PublishedDate = new DateTime(1949, 6, 8),
                    PageCount = 328,
                    Genre = "Dystopian",
                    CreatedAt = DateTime.UtcNow
                }
            );

            await db.SaveChangesAsync();
        }
    }
}
