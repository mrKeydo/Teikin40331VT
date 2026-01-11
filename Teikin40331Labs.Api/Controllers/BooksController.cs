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
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BooksController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        /// <summary>
        /// Сохранение изображения книги
        /// </summary>
        /// <param name="id">Id книги</param>
        /// <param name="image">файл изображения</param>
        /// <returns></returns>
        [HttpPost("{id}/image")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SaveImage(int id, IFormFile image)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            // Путь к папке wwwroot/Images
            var imagesPath = Path.Combine(_env.WebRootPath, "Images");
            if (!Directory.Exists(imagesPath))
                Directory.CreateDirectory(imagesPath);

            // Случайное имя файла + исходное расширение
            var randomName = Path.GetRandomFileName();
            var extension = Path.GetExtension(image.FileName);
            var fileName = Path.ChangeExtension(randomName, extension);

            var filePath = Path.Combine(imagesPath, fileName);

            // Сохраняем файл
            using var stream = System.IO.File.OpenWrite(filePath);
            await image.CopyToAsync(stream);

            // Формируем URL
            var host = $"{Request.Scheme}://{Request.Host}";
            book.CoverImage = $"{host}/Images/{fileName}";

            await _context.SaveChangesAsync();

            return Ok(new { Url = book.CoverImage });
        }


            // GET: api/Books?author=ivan-ivanov
            [HttpGet]
        public async Task<ActionResult<ResponseData<List<Book>>>> GetBooks([FromQuery] string? author)
        {
            IQueryable<Book> query = _context.Books.Include(b => b.Author);

            if (!string.IsNullOrWhiteSpace(author))
            {
                var aNormalized = author.Trim().ToLower();
                query = query.Where(b => b.Author != null && b.Author.NormalizedName.ToLower() == aNormalized);
            }

            var books = await query.ToListAsync();
            return ResponseData<List<Book>>.OK(books);
        }

        // GET: api/Books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseData<Book>>> GetBook(int id)
        {
            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
                return ResponseData<Book>.Error($"Book with id={id} not found");
            return ResponseData<Book>.OK(book);
        }

        // PUT: api/Books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, Book book)
        {
            if (id != book.Id)
                return BadRequest();

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // POST: api/Books
        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetBook", new { id = book.Id }, book);
        }

        // DELETE: api/Books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}
