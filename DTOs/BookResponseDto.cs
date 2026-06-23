using System.Collections.Generic;

namespace BookStore.DTOs
{
    public record BookResponseDto(
     int Id,
     string Title,
     int Year,
     int PageCount,
     string Isbn, 
     string AuthorName,
     List<string> Tags
 )
    {
        public BookResponseDto() : this(0, string.Empty, 0, 0, string.Empty, string.Empty, new List<string>())
        {
        }
    }
}