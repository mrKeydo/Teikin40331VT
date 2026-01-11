using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Teikin40331Labs.UI.Controllers
{
    public class BookController : Controller
    {
        private IBookService _bookService;
        private IAuthorService _authorService;

        public BookController(IBookService bookService, IAuthorService authorService)
        {
            _bookService = bookService;
            _authorService = authorService; 
            _authorService = authorService;
        }

        // /Book?author=pushkin
        public async Task<IActionResult> Index(string? author)
        {
            // Получаем список авторов (категорий)
            var authorsResponse = await _authorService.GetAuthorListAsync();
            var authors = authorsResponse.Data ?? new List<Author>();
            ViewBag.Authors = authors;

            // Имя текущей категории (для отображения в dropdown)
            if (string.IsNullOrWhiteSpace(author))
            {
                ViewData["currentCategory"] = "Все";
            }
            else
            {
                var cur = authors.FirstOrDefault(a => a.NormalizedName.Equals(author, StringComparison.OrdinalIgnoreCase));
                ViewData["currentCategory"] = cur?.Name ?? "Все";
            }

            // Получаем список книг (с учётом фильтра)
            var bookResponse = await _bookService.GetBookListAsync(author);
            if (!bookResponse.Success)
                return NotFound(string.Join(", ", bookResponse.ErrorMessage));

            return View(bookResponse.Data);
        }
    }
}