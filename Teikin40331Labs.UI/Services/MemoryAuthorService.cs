//using Teikin40331Labs.Domain.Entites;
//using Teikin40331Labs.Domain.Models;

//namespace Teikin40331Labs.UI.Services
//{
//    public class MemoryAuthorService : IAuthorService
//    {
//        private List<Author> _authors;

//        public MemoryAuthorService()
//        {
//            _authors = new List<Author>
//            {
//                new Author { Id = 1, Name = "А. Пушкин", NormalizedName = "pushkin" },
//                new Author { Id = 2, Name = "Л. Толстой", NormalizedName = "tolstoy" },
//                new Author { Id = 3, Name = "Ф. Достоевский", NormalizedName = "dostoevsky" },
//                new Author { Id = 4, Name = "М. Булгаков", NormalizedName = "bulgakov" }
//            };
//        }

//        public Task<ResponseData<List<Author>>> GetAuthorListAsync()
//        {
//            var result = ResponseData<List<Author>>.OK(_authors);
//            return Task.FromResult(result);
//        }
//    }
//}
