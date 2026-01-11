using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Teikin40331Labs.Domain.Entites;
using Teikin40331Labs.Domain.Models;

namespace Teikin40331Labs.UI.Services
{
    public class ApiBookService : IBookService
    {
        private readonly HttpClient httpClient;
        public ApiBookService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<ResponseData<List<Book>>> GetBookListAsync(string? author)
        {
            var queryData = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(author))
                queryData.Add("author", author);

            var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString("", queryData);
            var result = await httpClient.GetAsync(httpClient.BaseAddress + query);

            if (result.IsSuccessStatusCode)
                return await result.Content.ReadFromJsonAsync<ResponseData<List<Book>>>();

            return ResponseData<List<Book>>.Error("Ошибка чтения API");
        }

        public async Task<ResponseData<Book>> GetBookByIdAsync(int id)
        {
            var result = await httpClient.GetAsync($"{httpClient.BaseAddress}{id}");
            if (result.IsSuccessStatusCode)
                return await result.Content.ReadFromJsonAsync<ResponseData<Book>>();

            return ResponseData<Book>.Error($"Ошибка при получении книги с Id={id}");
        }

        public async Task<ResponseData<Book>> CreateBookAsync(Book book, IFormFile? formFile)
        {
            var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress, book);
            if (!response.IsSuccessStatusCode)
                return ResponseData<Book>.Error($"Не удалось создать книгу: {response.StatusCode}");

            var createdBook = await response.Content.ReadFromJsonAsync<Book>();

            if (formFile != null && createdBook != null)
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{httpClient.BaseAddress}{createdBook.Id}/image")
                };

                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "image", formFile.FileName);

                request.Content = content;

                response = await httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                    return ResponseData<Book>.Error($"Не удалось сохранить изображение: {response.StatusCode}");

                // Обновляем URL изображения у объекта
                var result = await response.Content.ReadFromJsonAsync<dynamic>();
                if (result != null && result.Url != null)
                    createdBook.CoverImage = result.Url;
            }

            return ResponseData<Book>.OK(createdBook);
        }

        public async Task UpdateBookAsync(int id, Book book, IFormFile? formFile)
        {
            using var content = new MultipartFormDataContent();

            if (formFile != null)
            {
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "formFile", formFile.FileName);
            }

            content.Add(new StringContent(book.Title ?? ""), "Title");
            content.Add(new StringContent(book.Description ?? ""), "Description");
            content.Add(new StringContent(book.Rating.ToString()), "Rating");
            content.Add(new StringContent(book.AuthorId.ToString()), "AuthorId");

            await httpClient.PutAsync($"{httpClient.BaseAddress}{id}", content);
        }

        public async Task DeleteBookAsync(int id)
        {
            await httpClient.DeleteAsync($"{httpClient.BaseAddress}{id}");
        }
    }
}
