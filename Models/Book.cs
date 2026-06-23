using BookStore.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }
    public int PageCount { get; set; }
    public string Isbn { get; set; }  

    public int AuthorId { get; set; }
    public Author Author { get; set; }
    public List<BookTag> BookTags { get; set; } = new List<BookTag>();
}