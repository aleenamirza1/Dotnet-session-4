using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookStore.DTOs;
using BookStore.Services;
using BookStore.Data;
using BookStore.Exceptions;

namespace BookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly InMemoryStore _db;  

        public BookController(IBookService bookService, InMemoryStore db)
        {
            _bookService = bookService;
            _db = db;  
        }

        [HttpGet("linq-queries")]
        public IActionResult GetLinqQueries()
        {
            var results = new Dictionary<string, object>();

            // QUERY 1: Filter by author (J.K. Rowling - AuthorId = 1)
            results["Query1_FilterByAuthor"] = _db.Books
                .Where(b => b.AuthorId == 1)
                .Select(b => new { b.Id, b.Title, b.Year })
                .ToList();

            // QUERY 2: Select titles sorted alphabetically
            results["Query2_SortedTitles"] = _db.Books
                .OrderBy(b => b.Title)
                .Select(b => b.Title)
                .ToList();

            // QUERY 3: Group by author with count
            results["Query3_GroupByAuthor"] = _db.Books
                .GroupBy(b => b.AuthorId)
                .Select(g => new
                {
                    AuthorName = _db.Authors.First(a => a.Id == g.Key).Name,
                    BookCount = g.Count()
                })
                .ToList();

            // QUERY 4: Average pages
            results["Query4_AveragePages"] = _db.Books
                .Average(b => b.PageCount);

            // QUERY 5: Any book > 500 pages
            results["Query5_AnyOver500"] = new
            {
                HasLongBook = _db.Books.Any(b => b.PageCount > 500),
                LongBooks = _db.Books
                    .Where(b => b.PageCount > 500)
                    .Select(b => new { b.Title, b.PageCount })
                    .ToList()
            };

            // QUERY 6: FirstOrDefault by Id (ID = 4)
            var bookById = _db.Books.FirstOrDefault(b => b.Id == 4);
            results["Query6_FirstOrDefaultById"] = bookById != null ? new
            {
                bookById.Id,
                bookById.Title,
                bookById.Year,
                bookById.PageCount,
                AuthorName = bookById.Author?.Name
            } : null;

            // QUERY 7: Join books + authors
            results["Query7_JoinBooksAuthors"] = _db.Books
                .Join(_db.Authors,
                      book => book.AuthorId,
                      author => author.Id,
                      (book, author) => new
                      {
                          Title = book.Title,
                          AuthorName = author.Name,
                          Year = book.Year,
                          Pages = book.PageCount
                      })
                .ToList();

            // QUERY 8: Top 3 longest books
            results["Query8_Top3Longest"] = _db.Books
                .OrderByDescending(b => b.PageCount)
                .Take(3)
                .Select(b => new
                {
                    Title = b.Title,
                    Pages = b.PageCount,
                    AuthorName = b.Author.Name
                })
                .ToList();

            return Ok(results);
        }

        [HttpGet]
        public async Task<ActionResult<List<BookResponseDto>>> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookResponseDto>> GetById(int id)
        {
            try
            {
                var book = await _bookService.GetByIdAsync(id);
                return Ok(book);
            }
            catch (BookNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<BookResponseDto>> Create([FromBody] BookCreateDto bookDto)
        {
            var createdBook = await _bookService.CreateAsync(bookDto);
            return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);
        }

        [HttpPut]
        public async Task<ActionResult<BookResponseDto>> Update([FromBody] BookUpdateDto bookDto)
        {
            try
            {
                var updatedBook = await _bookService.UpdateAsync(bookDto);
                return Ok(updatedBook);
            }
            catch (BookNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _bookService.DeleteAsync(id);
            if (!deleted)
                return NotFound($"Book with ID {id} not found");

            return NoContent();
        }
    }
}