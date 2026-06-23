using Microsoft.EntityFrameworkCore;
using BookStore.Models;
using System;
using System.Linq;

namespace BookStore.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Authors.Any())
            {
                return; 
            }

            var authors = new[]
            {
                new Author { Id = 1, Name = "J.K. Rowling" },
                new Author { Id = 2, Name = "George R.R. Martin" },
                new Author { Id = 3, Name = "J.R.R. Tolkien" }
            };

            context.Authors.AddRange(authors);
            context.SaveChanges();

            var books = new[]
            {
                new Book { Id = 1, Title = "Harry Potter and the Philosopher's Stone", Year = 1997, PageCount = 223, AuthorId = 1, Isbn = "978-0-7475-3269-9" },
                new Book { Id = 2, Title = "Harry Potter and the Chamber of Secrets", Year = 1998, PageCount = 251, AuthorId = 1, Isbn = "978-0-7475-3849-3" },
                new Book { Id = 3, Title = "Harry Potter and the Prisoner of Azkaban", Year = 1999, PageCount = 317, AuthorId = 1, Isbn = "978-0-7475-4215-5" },
                new Book { Id = 4, Title = "A Game of Thrones", Year = 1996, PageCount = 694, AuthorId = 2, Isbn = "978-0-553-57340-4" },
                new Book { Id = 5, Title = "A Clash of Kings", Year = 1998, PageCount = 768, AuthorId = 2, Isbn = "978-0-553-57990-1" },
                new Book { Id = 6, Title = "A Storm of Swords", Year = 2000, PageCount = 973, AuthorId = 2, Isbn = "978-0-553-57342-8" },
                new Book { Id = 7, Title = "The Hobbit", Year = 1937, PageCount = 310, AuthorId = 3, Isbn = "978-0-261-10221-7" },
                new Book { Id = 8, Title = "The Fellowship of the Ring", Year = 1954, PageCount = 423, AuthorId = 3, Isbn = "978-0-261-10235-4" }
            };

            context.Books.AddRange(books);
            context.SaveChanges();

            var tags = new[]
            {
                new Tag { Id = 1, Name = "Fantasy" },
                new Tag { Id = 2, Name = "Fiction" },
                new Tag { Id = 3, Name = "Adventure" },
                new Tag { Id = 4, Name = "Classic" }
            };

            context.Tags.AddRange(tags);
            context.SaveChanges();

            var bookTags = new[]
            {
                new BookTag { BookId = 1, TagId = 1 },
                new BookTag { BookId = 1, TagId = 2 }, 
                new BookTag { BookId = 1, TagId = 3 },
                new BookTag { BookId = 4, TagId = 1 },
                new BookTag { BookId = 4, TagId = 2 }, 
                new BookTag { BookId = 7, TagId = 1 }, 
                new BookTag { BookId = 7, TagId = 2 }, 
                new BookTag { BookId = 7, TagId = 3 },
                new BookTag { BookId = 7, TagId = 4 }  
            };

            context.BookTags.AddRange(bookTags);
            context.SaveChanges();
        }
    }
}