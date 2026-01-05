using BibliotekaAPI.Data;
using BibliotekaAPI.DTOs;
using BibliotekaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaAPI.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] int? authorId)
        {
            var query = _context.Books.Include(b => b.Author).AsQueryable();

            if (authorId.HasValue)
            {
                query = query.Where(b => b.AuthorId == authorId.Value);
            }

            var books = await query
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Year = b.Year,
                    Author = b.Author != null ? new AuthorDto
                    {
                        Id = b.Author.Id,
                        FirstName = b.Author.FirstName,
                        LastName = b.Author.LastName
                    } : null
                })
                .ToListAsync();

            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = book.Author != null ? new AuthorDto
                {
                    Id = book.Author.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName
                } : null
            };

            return Ok(bookDto);
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createBookDto)
        {
            if (string.IsNullOrWhiteSpace(createBookDto.Title))
            {
                return BadRequest(new { error = "Title is required" });
            }

            if (createBookDto.Year < 0)
            {
                return BadRequest(new { error = "Year cannot be negative" });
            }

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == createBookDto.AuthorId);
            if (!authorExists)
            {
                return BadRequest(new { error = "Author not found" });
            }

            var book = new Book
            {
                Title = createBookDto.Title,
                Year = createBookDto.Year,
                AuthorId = createBookDto.AuthorId
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            await _context.Entry(book).Reference(b => b.Author).LoadAsync();

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = book.Author != null ? new AuthorDto
                {
                    Id = book.Author.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName
                } : null
            };

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, bookDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, UpdateBookDto updateBookDto)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(updateBookDto.Title))
            {
                return BadRequest(new { error = "Title is required" });
            }

            if (updateBookDto.Year < 0)
            {
                return BadRequest(new { error = "Year cannot be negative" });
            }

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == updateBookDto.AuthorId);
            if (!authorExists)
            {
                return BadRequest(new { error = "Author not found" });
            }

            book.Title = updateBookDto.Title;
            book.Year = updateBookDto.Year;
            book.AuthorId = updateBookDto.AuthorId;

            await _context.SaveChangesAsync();

            await _context.Entry(book).Reference(b => b.Author).LoadAsync();

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = book.Author != null ? new AuthorDto
                {
                    Id = book.Author.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName
                } : null
            };

            return Ok(bookDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
