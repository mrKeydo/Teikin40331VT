using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Teikin40331Labs.UI.Areas.Admin.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;

        public EditModel(IBookService bookService, IAuthorService authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }

        [BindProperty]
        public Book Book { get; set; } = new Book();

        public List<Author> Authors { get; set; } = new List<Author>();

        [BindProperty]
        public IFormFile? CoverFile { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var result = await _bookService.GetBookByIdAsync(id);
            if (!result.Success) return NotFound();

            Book = result.Data!;
            var authorsResult = await _authorService.GetAuthorListAsync();
            Authors = authorsResult.Data ?? new List<Author>();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            await _bookService.UpdateBookAsync(Book.Id, Book, CoverFile);
            return RedirectToPage("Index");
        }
    }
}
