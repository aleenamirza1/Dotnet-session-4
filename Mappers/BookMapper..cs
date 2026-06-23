using System.Collections.Generic;
using System.Linq;
using BookStore.DTOs;
using BookStore.Models;

namespace BookStore.Mappers
{
    public static class BookMapper
    {
        public static Book ToEntity(BookCreateDto dto, Author author)
        {
            return new Book
            {
                Title = dto.Title,
                Year = dto.Year,
                PageCount = dto.PageCount,
                AuthorId = dto.AuthorId,
                Isbn = dto.Isbn,
                Author = author
            };
        }

        public static void ApplyUpdate(Book entity, BookUpdateDto dto, Author author)
        {
            entity.Title = dto.Title;
            entity.Year = dto.Year;
            entity.PageCount = dto.PageCount;
            entity.AuthorId = dto.AuthorId;
            entity.Isbn = dto.Isbn;
            entity.Author = author;
        }

        public static BookResponseDto ToResponse(Book entity)
        {
            return new BookResponseDto(
                entity.Id,
                entity.Title,
                entity.Year,
                entity.PageCount,
                 entity.Isbn,
                entity.Author?.Name ?? "Unknown",
                entity.BookTags?.Select(bt => bt.Tag?.Name).ToList() ?? new List<string>()
            );
        }

        public static List<BookResponseDto> ToResponseList(IEnumerable<Book> entities)
        {
            return entities.Select(ToResponse).ToList();
        }
    }
}