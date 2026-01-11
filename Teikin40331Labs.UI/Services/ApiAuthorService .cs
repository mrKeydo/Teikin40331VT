using System.Net.Http;
using System.Net.Http.Json;
using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.Domain.Models;

namespace Teikin40331Labs.UI.Services
{
    public class ApiAuthorService : IAuthorService
    {
        private readonly HttpClient httpClient;
        public ApiAuthorService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<ResponseData<List<Author>>> GetAuthorListAsync()
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<List<Author>>>();
            }
            return ResponseData<List<Author>>.Error("Ошибка чтения API");
        }
    }
}
