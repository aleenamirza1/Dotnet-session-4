using System.Collections.Generic;

namespace BookStore.DTOs
{
    public class BookResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public int PageCount { get; set; }
        public string AuthorName { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
    }
}