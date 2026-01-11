using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.Domain.Models;

namespace Teikin40331Labs.UI.Services
{
    public interface IAuthorService
    {
        /// <summary>
        /// Получение списка всех авторов
        /// </summary>
        public Task<ResponseData<List<Author>>> GetAuthorListAsync();
    }
}
