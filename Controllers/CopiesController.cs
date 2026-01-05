using BibliotekaAPI.Data;
using BibliotekaAPI.DTOs;
using BibliotekaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaAPI.Controllers
{
    [ApiController]
    [Route("copies")]
    public class CopiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CopiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CopyDto>>> GetCopies()
        {
            var copies = await _context.Copies
                .Include(c => c.Book)
                    .ThenInclude(b => b!.Author)
                .Select(c => new CopyDto
                {
                    Id = c.Id,
                    BookId = c.BookId,
                    Book = c.Book != null ? new BookDto
                    {
                        Id = c.Book.Id,
                        Title = c.Book.Title,
                        Year = c.Book.Year,
                        Author = c.Book.Author != null ? new AuthorDto
                        {
                            Id = c.Book.Author.Id,
                            FirstName = c.Book.Author.FirstName,
                            LastName = c.Book.Author.LastName
                        } : null
                    } : null
                })
                .ToListAsync();

            return Ok(copies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CopyDto>> GetCopy(int id)
        {
            var copy = await _context.Copies
                .Include(c => c.Book)
                    .ThenInclude(b => b!.Author)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (copy == null)
            {
                return NotFound();
            }

            var copyDto = new CopyDto
            {
                Id = copy.Id,
                BookId = copy.BookId,
                Book = copy.Book != null ? new BookDto
                {
                    Id = copy.Book.Id,
                    Title = copy.Book.Title,
                    Year = copy.Book.Year,
                    Author = copy.Book.Author != null ? new AuthorDto
                    {
                        Id = copy.Book.Author.Id,
                        FirstName = copy.Book.Author.FirstName,
                        LastName = copy.Book.Author.LastName
                    } : null
                } : null
            };

            return Ok(copyDto);
        }

        [HttpPost]
        public async Task<ActionResult<CopyDto>> CreateCopy(CreateCopyDto createCopyDto)
        {
            var bookExists = await _context.Books.AnyAsync(b => b.Id == createCopyDto.BookId);
            if (!bookExists)
            {
                return BadRequest(new { error = "Book not found" });
            }

            var copy = new Copy
            {
                BookId = createCopyDto.BookId
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            await _context.Entry(copy)
                .Reference(c => c.Book)
                .LoadAsync();

            if (copy.Book != null)
            {
                await _context.Entry(copy.Book)
                    .Reference(b => b.Author)
                    .LoadAsync();
            }

            var copyDto = new CopyDto
            {
                Id = copy.Id,
                BookId = copy.BookId,
                Book = copy.Book != null ? new BookDto
                {
                    Id = copy.Book.Id,
                    Title = copy.Book.Title,
                    Year = copy.Book.Year,
                    Author = copy.Book.Author != null ? new AuthorDto
                    {
                        Id = copy.Book.Author.Id,
                        FirstName = copy.Book.Author.FirstName,
                        LastName = copy.Book.Author.LastName
                    } : null
                } : null
            };

            return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copyDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCopy(int id, UpdateCopyDto updateCopyDto)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            var bookExists = await _context.Books.AnyAsync(b => b.Id == updateCopyDto.BookId);
            if (!bookExists)
            {
                return BadRequest(new { error = "Book not found" });
            }

            copy.BookId = updateCopyDto.BookId;

            await _context.SaveChangesAsync();

            await _context.Entry(copy)
                .Reference(c => c.Book)
                .LoadAsync();

            if (copy.Book != null)
            {
                await _context.Entry(copy.Book)
                    .Reference(b => b.Author)
                    .LoadAsync();
            }

            var copyDto = new CopyDto
            {
                Id = copy.Id,
                BookId = copy.BookId,
                Book = copy.Book != null ? new BookDto
                {
                    Id = copy.Book.Id,
                    Title = copy.Book.Title,
                    Year = copy.Book.Year,
                    Author = copy.Book.Author != null ? new AuthorDto
                    {
                        Id = copy.Book.Author.Id,
                        FirstName = copy.Book.Author.FirstName,
                        LastName = copy.Book.Author.LastName
                    } : null
                } : null
            };

            return Ok(copyDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
