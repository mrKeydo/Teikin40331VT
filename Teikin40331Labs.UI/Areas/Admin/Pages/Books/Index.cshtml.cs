using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Teikin40331Labs.UI.Areas.Admin.Pages.Books
{
    [Authorize(Policy ="admin")]
    public class IndexModel : PageModel
    {
        private readonly IBookService _bookService;

        public IndexModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public List<Book> Books { get; set; } = new List<Book>();

        public async Task OnGetAsync()
        {
            var result = await _bookService.GetBookListAsync(null);
            Books = result.Data ?? new List<Book>();
        }
    }
}
