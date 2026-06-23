using BookStore.Data;
using BookStore.DTOs;
using BookStore.Exceptions;
using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly AppDbContext _context; 

        public BooksController(IBookService bookService, AppDbContext context)
        {
            _bookService = bookService;
            _context = context;
        }

        [HttpGet("linq-queries")]
        [AllowAnonymous]
        public async Task<IActionResult> GetLinqQueries()
        {
            var results = new Dictionary<string, object>();

            // QUERY 1: Filter by author
            results["Query1_FilterByAuthor"] = await _context.Books
                .Where(b => b.AuthorId == 1)
                .Select(b => new { b.Id, b.Title, b.Year })
                .ToListAsync();

            // QUERY 2: Select titles sorted
            results["Query2_SortedTitles"] = await _context.Books
                .OrderBy(b => b.Title)
                .Select(b => b.Title)
                .ToListAsync();

            // QUERY 3: Group by author
            results["Query3_GroupByAuthor"] = await _context.Books
                .GroupBy(b => b.AuthorId)
                .Select(g => new
                {
                    AuthorName = _context.Authors.First(a => a.Id == g.Key).Name,
                    BookCount = g.Count()
                })
                .ToListAsync();

            // QUERY 4: Average pages
            results["Query4_AveragePages"] = await _context.Books
                .AverageAsync(b => b.PageCount);

            // QUERY 5: Any > 500 pages
            var hasLongBook = await _context.Books.AnyAsync(b => b.PageCount > 500);
            var longBooks = await _context.Books
                .Where(b => b.PageCount > 500)
                .Select(b => new { b.Title, b.PageCount })
                .ToListAsync();
            results["Query5_AnyOver500"] = new { HasLongBook = hasLongBook, LongBooks = longBooks };

            // QUERY 6: FirstOrDefault by Id
            var bookById = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == 4);
            results["Query6_FirstOrDefaultById"] = bookById != null ? new
            {
                bookById.Id,
                bookById.Title,
                bookById.Year,
                bookById.PageCount,
                AuthorName = bookById.Author?.Name
            } : null;

            // QUERY 7: Join books + authors
            results["Query7_JoinBooksAuthors"] = await _context.Books
                .Join(_context.Authors,
                      book => book.AuthorId,
                      author => author.Id,
                      (book, author) => new
                      {
                          Title = book.Title,
                          AuthorName = author.Name,
                          Year = book.Year,
                          Pages = book.PageCount
                      })
                .ToListAsync();

            // QUERY 8: Top 3 longest
            results["Query8_Top3Longest"] = await _context.Books
                .OrderByDescending(b => b.PageCount)
                .Take(3)
                .Select(b => new
                {
                    Title = b.Title,
                    Pages = b.PageCount,
                    AuthorName = b.Author.Name
                })
                .ToListAsync();

            return Ok(results);
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<List<BookResponseDto>>> GetAll(
            [FromQuery] string? author = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var books = await _bookService.GetAllAsync(author, page, pageSize);
            return Ok(books);
        }

        // GET: api/books/5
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
                return NotFound(new ProblemDetails
                {
                    Title = "Book Not Found",
                    Status = 404,
                    Detail = ex.Message,
                    Instance = $"/api/books/{id}"
                });
            }
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<BookResponseDto>> Create([FromBody] BookCreateDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdBook = await _bookService.CreateAsync(bookDto);
            return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);
        }

        // PUT: api/books
        [HttpPut]
        public async Task<ActionResult<BookResponseDto>> Update([FromBody] BookUpdateDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedBook = await _bookService.UpdateAsync(bookDto);
                return Ok(updatedBook);
            }
            catch (BookNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Book Not Found",
                    Status = 404,
                    Detail = ex.Message,
                    Instance = "/api/books"
                });
            }
        }

        // DELETE: api/books/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _bookService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new ProblemDetails
                {
                    Title = "Book Not Found",
                    Status = 404,
                    Detail = $"Book with ID {id} was not found.",
                    Instance = $"/api/books/{id}"
                });

            return NoContent();
        }
    }
}