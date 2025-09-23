using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using BookLibrary.Models.Dtos;

namespace BookLibrary.Services
{
    public class OpenLibraryService
    {
        private readonly HttpClient _http;

        public OpenLibraryService(HttpClient httpClient)
        {
            _http = httpClient;
            _http.BaseAddress = new Uri("https://openlibrary.org/");
        }

        public async Task<OpenLibrarySearchResponse?> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;

            // Example endpoint: https://openlibrary.org/search.json?q=harry+potter&limit=10
            var q = HttpUtility.UrlEncode(query);
            var resp = await _http.GetAsync($"/search.json?q={q}&limit=10");
            resp.EnsureSuccessStatusCode();
            var stream = await resp.Content.ReadAsStreamAsync();
            var result = await JsonSerializer.DeserializeAsync<OpenLibrarySearchResponse>(
                stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
            return result;
        }
    }
}