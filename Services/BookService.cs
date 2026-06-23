using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookStore.Data;
using BookStore.DTOs;
using BookStore.Exceptions;
using BookStore.Mappers;

namespace BookStore.Services
{
    public class BookService : IBookService
    {
        private readonly InMemoryStore _db;

        public BookService(InMemoryStore db)
        {
            _db = db;
        }

        public async Task<List<BookResponseDto>> GetAllAsync(string? author = null, int page = 1, int pageSize = 10)
        {
            return await Task.Run(() =>
            {
                var query = _db.Books.AsQueryable();

                if (!string.IsNullOrWhiteSpace(author))
                {
                    query = query.Where(b =>
                        b.Author != null &&
                        b.Author.Name.Contains(author, StringComparison.OrdinalIgnoreCase)
                    );
                }

                var pagedBooks = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return BookMapper.ToResponseList(pagedBooks);
            });
        }

        public async Task<BookResponseDto> GetByIdAsync(int id)
        {
            return await Task.Run(() =>
            {
                var book = _db.Books.FirstOrDefault(b => b.Id == id);

                if (book == null)
                    throw new BookNotFoundException(id);

                return BookMapper.ToResponse(book);
            });
        }

        public async Task<BookResponseDto> CreateAsync(BookCreateDto bookDto)
        {
            return await Task.Run(() =>
            {
                var author = _db.Authors.FirstOrDefault(a => a.Id == bookDto.AuthorId);
                if (author == null)
                    throw new Exception($"Author with ID {bookDto.AuthorId} not found");

                var newBook = BookMapper.ToEntity(bookDto, author);
                newBook.Id = _db.Books.Any() ? _db.Books.Max(b => b.Id) + 1 : 1;

                _db.Books.Add(newBook);

                return BookMapper.ToResponse(newBook);
            });
        }

        public async Task<BookResponseDto> UpdateAsync(BookUpdateDto bookDto)
        {
            return await Task.Run(() =>
            {
                var existingBook = _db.Books.FirstOrDefault(b => b.Id == bookDto.Id);

                if (existingBook == null)
                    throw new BookNotFoundException(bookDto.Id);

                var author = _db.Authors.FirstOrDefault(a => a.Id == bookDto.AuthorId);
                if (author == null)
                    throw new Exception($"Author with ID {bookDto.AuthorId} not found");

                BookMapper.ApplyUpdate(existingBook, bookDto, author);

                return BookMapper.ToResponse(existingBook);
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