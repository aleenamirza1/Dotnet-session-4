using Microsoft.EntityFrameworkCore;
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
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookResponseDto>> GetAllAsync(string? author = null, int page = 1, int pageSize = 10)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookTags)
                    .ThenInclude(bt => bt.Tag)
                .AsNoTracking() 
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(b =>
                    b.Author != null &&
                    b.Author.Name.Contains(author, StringComparison.OrdinalIgnoreCase)
                );
            }

            var pagedBooks = await query
                .Skip((page - 1) * pageSize) 
                .Take(pageSize)              
                .ToListAsync();

            return BookMapper.ToResponseList(pagedBooks);
        }

        public async Task<BookResponseDto> GetByIdAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookTags)
                    .ThenInclude(bt => bt.Tag)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                throw new BookNotFoundException(id);

            return BookMapper.ToResponse(book);
        }

        public async Task<BookResponseDto> CreateAsync(BookCreateDto bookDto)
        {
            var author = await _context.Authors.FindAsync(bookDto.AuthorId);
            if (author == null)
                throw new Exception($"Author with ID {bookDto.AuthorId} not found");

            var newBook = BookMapper.ToEntity(bookDto, author);
            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();

            return BookMapper.ToResponse(newBook);
        }

        public async Task<BookResponseDto> UpdateAsync(BookUpdateDto bookDto)
        {
            var existingBook = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookTags)
                    .ThenInclude(bt => bt.Tag)
                .FirstOrDefaultAsync(b => b.Id == bookDto.Id);

            if (existingBook == null)
                throw new BookNotFoundException(bookDto.Id);

            var author = await _context.Authors.FindAsync(bookDto.AuthorId);
            if (author == null)
                throw new Exception($"Author with ID {bookDto.AuthorId} not found");

            BookMapper.ApplyUpdate(existingBook, bookDto, author);
            await _context.SaveChangesAsync();

            return BookMapper.ToResponse(existingBook);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}