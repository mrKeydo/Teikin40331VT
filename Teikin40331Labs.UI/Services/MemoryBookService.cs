//using Teikin40331Labs.Domain.Entites;
//using Teikin40331Labs.Domain.Models;

//namespace Teikin40331Labs.UI.Services
//{
//    public class MemoryBookService : IBookService
//    {
//        private List<Book> _books;
//        private List<Author> _authors;

//        public MemoryBookService(IAuthorService authorService)
//        {
//            // Получаем список авторов из IAuthorService (имитация)
//            _authors = authorService.GetAuthorListAsync().Result.Data ?? new List<Author>();
//            _books = new List<Book>();
//            SetupData();
//        }

//        /// <summary>
//        /// Инициализация данных (минимум 4 книги)
//        /// Обрати внимание: файлы обложек должны лежать в wwwroot/Images
//        /// </summary>
//        private void SetupData()
//        {
//            _books = new List<Book>
//            {
//                new Book { Id = 1, Title = "Евгений Онегин", Description = "Роман в стихах", Rating = 9, CoverImage = "Images/Onegin.jpg", AuthorId = _authors.First(a => a.NormalizedName == "pushkin").Id },
//                new Book { Id = 2, Title = "Война и мир", Description = "Эпопея", Rating = 10, CoverImage = "Images/WarAndPeace.jpg", AuthorId = _authors.First(a => a.NormalizedName == "tolstoy").Id },
//                new Book { Id = 3, Title = "Преступление и наказание", Description = "Психологический роман", Rating = 9, CoverImage = "Images/CrimeAndPunishment.jpg", AuthorId = _authors.First(a => a.NormalizedName == "dostoevsky").Id },
//                new Book { Id = 4, Title = "Мастер и Маргарита", Description = "Фантастическая повесть", Rating = 10, CoverImage = "Images/MasterAndMargarita.jpg", AuthorId = _authors.First(a => a.NormalizedName == "bulgakov").Id }
//            };

//            // Подвяжем навигационные свойства (опционально)
//            foreach (var b in _books)
//            {
//                b.Author = _authors.FirstOrDefault(a => a.Id == b.AuthorId);
//            }
//        }

//        public Task<ResponseData<List<Book>>> GetBookListAsync(string? author)
//        {
//            IEnumerable<Book> query = _books;

//            if (!string.IsNullOrWhiteSpace(author))
//            {
//                // Находим автора по NormalizedName (без учета регистра)
//                var auth = _authors.FirstOrDefault(a =>
//                    a.NormalizedName.Equals(author.Trim(), StringComparison.OrdinalIgnoreCase));

//                if (auth != null)
//                    query = query.Where(b => b.AuthorId == auth.Id);
//                else
//                    query = Enumerable.Empty<Book>();
//            }

//            var result = ResponseData<List<Book>>.OK(query.ToList());
//            return Task.FromResult(result);
//        }

       
//        public Task<ResponseData<Book>> GetBookByIdAsync(int id) => throw new NotImplementedException();
//        public Task UpdateBookAsync(int id, Book book, IFormFile? formFile) => throw new NotImplementedException();
//        public Task DeleteBookAsync(int id) => throw new NotImplementedException();
//        public Task<ResponseData<Book>> CreateBookAsync(Book book, IFormFile? formFile) => throw new NotImplementedException();
//    }
//}
