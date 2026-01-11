using Teikin40331Labs.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Teikin40331Labs.UI.Areas.Admin.Pages.Books
{
    public class DeleteModel : PageModel
    {
        private readonly IBookService _bookService;

        public DeleteModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        [BindProperty]
        public int BookId { get; set; }

        public string? Title { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var result = await _bookService.GetBookByIdAsync(id);
            if (!result.Success) return NotFound();

            BookId = id;
            Title = result.Data!.Title;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _bookService.DeleteBookAsync(BookId);
            return RedirectToPage("Index");
        }
    }
}
