using Biblioteka_API_WO.Data;
using Biblioteka_API_WO.DTOs;
using Biblioteka_API_WO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka_API_WO.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
        {
            var authors = await _context.Authors.ToListAsync();
            var dtos = authors.Select(a => new AuthorDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName
            });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDto>> GetAuthor(string id)
        {
            if (!int.TryParse(id, out int authorId)) return NotFound();

            var author = await _context.Authors.FindAsync(authorId);
            if (author == null) return NotFound();

            return new AuthorDto
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName
            };
        }

        [HttpPost]
        public async Task<ActionResult<AuthorDto>> CreateAuthor(CreateUpdateAuthorDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var author = new Author
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            var responseDto = new AuthorDto
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName
            };

            return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, responseDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(string id, CreateUpdateAuthorDto dto)
        {
            if (!int.TryParse(id, out int authorId)) return NotFound();

            var author = await _context.Authors.FindAsync(authorId);
            if (author == null) return NotFound();

            author.FirstName = dto.FirstName;
            author.LastName = dto.LastName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(string id)
        {
            if (!int.TryParse(id, out int authorId)) return NotFound();

            var author = await _context.Authors.FindAsync(authorId);
            if (author == null) return NotFound();

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}