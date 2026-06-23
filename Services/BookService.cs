using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookStore.Data;
using BookStore.DTOs;
using BookStore.Models;
using BookStore.Exceptions;  

namespace BookStore.Services
{
    public class BookService : IBookService
    {
        private readonly InMemoryStore _db;

        public BookService(InMemoryStore db)
        {
            _db = db;
        }

        public async Task<List<BookResponseDto>> GetAllAsync()
        {
            return await Task.Run(() =>
            {
                return _db.Books.Select(book => new BookResponseDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Year = book.Year,
                    PageCount = book.PageCount,
                    AuthorName = book.Author?.Name ?? "Unknown",
                    Tags = book.BookTags?.Select(bt => bt.Tag?.Name).ToList() ?? new List<string>()
                }).ToList();
            });
        }

        
        public async Task<BookResponseDto> GetByIdAsync(int id)
        {
            return await Task.Run(() =>
            {
                var book = _db.Books.FirstOrDefault(b => b.Id == id);

                if (book == null)
                    throw new BookNotFoundException(id);

                return new BookResponseDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Year = book.Year,
                    PageCount = book.PageCount,
                    AuthorName = book.Author?.Name ?? "Unknown",
                    Tags = book.BookTags?.Select(bt => bt.Tag?.Name).ToList() ?? new List<string>()
                };
            });
        }

        public async Task<BookResponseDto> CreateAsync(BookCreateDto bookDto)
        {
            return await Task.Run(() =>
            {
                int newId = _db.Books.Any() ? _db.Books.Max(b => b.Id) + 1 : 1;

                var newBook = new Book
                {
                    Id = newId,
                    Title = bookDto.Title,
                    Year = bookDto.Year,
                    PageCount = bookDto.PageCount,
                    AuthorId = bookDto.AuthorId,
                    Author = _db.Authors.FirstOrDefault(a => a.Id == bookDto.AuthorId)
                };

                _db.Books.Add(newBook);

                return new BookResponseDto
                {
                    Id = newBook.Id,
                    Title = newBook.Title,
                    Year = newBook.Year,
                    PageCount = newBook.PageCount,
                    AuthorName = newBook.Author?.Name ?? "Unknown",
                    Tags = new List<string>()
                };
            });
        }

        public async Task<BookResponseDto> UpdateAsync(BookUpdateDto bookDto)
        {
            return await Task.Run(() =>
            {
                var existingBook = _db.Books.FirstOrDefault(b => b.Id == bookDto.Id);

                if (existingBook == null)
                    throw new BookNotFoundException(bookDto.Id);

                existingBook.Title = bookDto.Title;
                existingBook.Year = bookDto.Year;
                existingBook.PageCount = bookDto.PageCount;
                existingBook.AuthorId = bookDto.AuthorId;
                existingBook.Author = _db.Authors.FirstOrDefault(a => a.Id == bookDto.AuthorId);

                return new BookResponseDto
                {
                    Id = existingBook.Id,
                    Title = existingBook.Title,
                    Year = existingBook.Year,
                    PageCount = existingBook.PageCount,
                    AuthorName = existingBook.Author?.Name ?? "Unknown",
                    Tags = existingBook.BookTags?.Select(bt => bt.Tag?.Name).ToList() ?? new List<string>()
                };
            });
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await Task.Run(() =>
            {
                var book = _db.Books.FirstOrDefault(b => b.Id == id);
                if (book == null) return false;

                _db.Books.Remove(book);

                var bookTags = _db.BookTags.Where(bt => bt.BookId == id).ToList();
                foreach (var bt in bookTags)
                {
                    _db.BookTags.Remove(bt);
                }

                return true;
            });
        }
    }
}