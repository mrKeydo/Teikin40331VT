using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.Domain.Models;

namespace Teikin40331Labs.UI.Services
{
    public interface IBookService
    {
        /// <summary>
        /// Получение списка всех книг
        /// </summary>
        /// <param name="author">нормализованное имя автора для фильтрации</param>
        public Task<ResponseData<List<Book>>> GetBookListAsync(string? author);

        /// <summary>
        /// Поиск книги по Id
        /// </summary>
        public Task<ResponseData<Book>> GetBookByIdAsync(int id);

        /// <summary>
        /// Обновление книги
        /// </summary>
        public Task UpdateBookAsync(int id, Book book, IFormFile? formFile);

        /// <summary>
        /// Удаление книги
        /// </summary>
        public Task DeleteBookAsync(int id);

        /// <summary>
        /// Создание книги
        /// </summary>
        public Task<ResponseData<Book>> CreateBookAsync(Book book, IFormFile? formFile);
    }
}
