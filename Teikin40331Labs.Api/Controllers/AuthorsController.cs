using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Teikin40331Labs.Api.Data;
using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.Domain.Models;

namespace Teikin40331Labs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Authors?book=название книги
        [HttpGet]
        public async Task<ActionResult<ResponseData<List<Author>>>> GetAuthors([FromQuery] string? book)
        {
            if (string.IsNullOrWhiteSpace(book))
            {
                var all = await _context.Authors.ToListAsync();
                return ResponseData<List<Author>>.OK(all);
            }

            var bLower = book.Trim().ToLower();

            // находим книги по Title и выбираем уникальных авторов
            var authors = await _context.Books
                .Include(b => b.Author)
                .Where(b => b.Title != null && b.Title.ToLower() == bLower)
                .Select(b => b.Author)
                .Where(a => a != null)
                .Distinct()
                .ToListAsync();

            return ResponseData<List<Author>>.OK(authors);
        }

        // GET: api/Authors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseData<Author>>> GetAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
                return ResponseData<Author>.Error($"Author with id={id} not found");
            return ResponseData<Author>.OK(author);
        }

        // PUT: api/Authors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAuthor(int id, Author author)
        {
            if (id != author.Id)
                return BadRequest();

            _context.Entry(author).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AuthorExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // POST: api/Authors
        [HttpPost]
        public async Task<ActionResult<Author>> PostAuthor(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetAuthor", new { id = author.Id }, author);
        }

        // DELETE: api/Authors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
                return NotFound();

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool AuthorExists(int id)
        {
            return _context.Authors.Any(e => e.Id == id);
        }
    }
}
