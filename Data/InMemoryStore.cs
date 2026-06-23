//using System;
//using System.Collections.Generic;
//using System.Linq;
//using BookStore.Models;

//namespace BookStore.Data
//{
//    public class InMemoryStore
//    {
//        public List<Author> Authors { get; set; } = new List<Author>();
//        public List<Book> Books { get; set; } = new List<Book>();
//        public List<Tag> Tags { get; set; } = new List<Tag>();
//        public List<BookTag> BookTags { get; set; } = new List<BookTag>();

//        public InMemoryStore()
//        {
//            SeedData();
//        }

//        private void SeedData()
//        {
//            var author1 = new Author { Id = 1, Name = "J.K. Rowling" };
//            var author2 = new Author { Id = 2, Name = "George R.R. Martin" };
//            var author3 = new Author { Id = 3, Name = "J.R.R. Tolkien" };

//            Authors.AddRange(new[] { author1, author2, author3 });

//            var book1 = new Book { Id = 1, Title = "Harry Potter and the Philosopher's Stone", Year = 1997, PageCount = 223, AuthorId = 1, Author = author1 };
//            var book2 = new Book { Id = 2, Title = "Harry Potter and the Chamber of Secrets", Year = 1998, PageCount = 251, AuthorId = 1, Author = author1 };
//            var book3 = new Book { Id = 3, Title = "Harry Potter and the Prisoner of Azkaban", Year = 1999, PageCount = 317, AuthorId = 1, Author = author1 };
//            var book4 = new Book { Id = 4, Title = "A Game of Thrones", Year = 1996, PageCount = 694, AuthorId = 2, Author = author2 };
//            var book5 = new Book { Id = 5, Title = "A Clash of Kings", Year = 1998, PageCount = 768, AuthorId = 2, Author = author2 };
//            var book6 = new Book { Id = 6, Title = "A Storm of Swords", Year = 2000, PageCount = 973, AuthorId = 2, Author = author2 };
//            var book7 = new Book { Id = 7, Title = "The Hobbit", Year = 1937, PageCount = 310, AuthorId = 3, Author = author3 };
//            var book8 = new Book { Id = 8, Title = "The Fellowship of the Ring", Year = 1954, PageCount = 423, AuthorId = 3, Author = author3 };

//            Books.AddRange(new[] { book1, book2, book3, book4, book5, book6, book7, book8 });

//            var tag1 = new Tag { Id = 1, Name = "Fantasy" };
//            var tag2 = new Tag { Id = 2, Name = "Fiction" };
//            var tag3 = new Tag { Id = 3, Name = "Adventure" };
//            var tag4 = new Tag { Id = 4, Name = "Classic" };

//            Tags.AddRange(new[] { tag1, tag2, tag3, tag4 });

//            var bookTags = new List<BookTag>
//            {
//                new BookTag { BookId = 1, Book = book1, TagId = 1, Tag = tag1 },
//                new BookTag { BookId = 1, Book = book1, TagId = 2, Tag = tag2 },
//                new BookTag { BookId = 1, Book = book1, TagId = 3, Tag = tag3 },
//                new BookTag { BookId = 4, Book = book4, TagId = 1, Tag = tag1 },
//                new BookTag { BookId = 4, Book = book4, TagId = 2, Tag = tag2 },
//                new BookTag { BookId = 7, Book = book7, TagId = 1, Tag = tag1 },
//                new BookTag { BookId = 7, Book = book7, TagId = 2, Tag = tag2 },
//                new BookTag { BookId = 7, Book = book7, TagId = 3, Tag = tag3 },
//                new BookTag { BookId = 7, Book = book7, TagId = 4, Tag = tag4 }
//            };

//            BookTags.AddRange(bookTags);

//            foreach (var book in Books)
//            {
//                book.BookTags = BookTags.Where(bt => bt.BookId == book.Id).ToList();
//            }

//            foreach (var tag in Tags)
//            {
//                tag.BookTags = BookTags.Where(bt => bt.TagId == tag.Id).ToList();
//            }
//        }
//    }
//}