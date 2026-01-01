using Biblioteka_API_WO.Data;
using Biblioteka_API_WO.DTOs;
using Biblioteka_API_WO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka_API_WO.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] int? authorId)
        {
            IQueryable<Book> query = _context.Books.Include(b => b.Author);

            if (authorId.HasValue)
            {
                query = query.Where(b => b.AuthorId == authorId.Value);
            }

            var books = await query.ToListAsync();

            var dtos = books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                Author = new AuthorDto
                {
                    Id = b.Author!.Id,
                    FirstName = b.Author.FirstName,
                    LastName = b.Author.LastName
                }
            });

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(string id)
        {
            if (!int.TryParse(id, out int bookId)) return NotFound();

            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null) return NotFound();

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = new AuthorDto
                {
                    Id = book.Author!.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName
                }
            };
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> CreateBook(CreateUpdateBookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var author = await _context.Authors.FindAsync(dto.AuthorId);
            if (author == null) return BadRequest("Author does not exist");

            var book = new Book
            {
                Title = dto.Title,
                Year = dto.Year,
                AuthorId = dto.AuthorId
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            await _context.Entry(book).Reference(b => b.Author).LoadAsync();

            var responseDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = new AuthorDto
                {
                    Id = book.Author!.Id,
                    FirstName = book.Author.FirstName,
                    LastName = book.Author.LastName
                }
            };

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, responseDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(string id, CreateUpdateBookDto dto)
        {
            if (!int.TryParse(id, out int bookId)) return NotFound();

            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound();

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId);
            if (!authorExists) return BadRequest("Author does not exist");

            book.Title = dto.Title;
            book.Year = dto.Year;
            book.AuthorId = dto.AuthorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(string id)
        {
            if (!int.TryParse(id, out int bookId)) return NotFound();

            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}