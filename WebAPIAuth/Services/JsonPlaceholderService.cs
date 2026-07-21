using System.Net.Http.Json;
using WebAPIAuth.Dto;
using WebAPIAuth.IService;

namespace WebAPIAuth.Services
{
    public class JsonPlaceholderService : IJsonPlaceholderService
    {
        private readonly HttpClient _httpClient;

        public JsonPlaceholderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<JsonPlaceholderUserDto?> GetUserAsync(int id)
        {
            var response = await _httpClient.GetAsync($"users/{id}"); //here the URL and all got from programm.cs.

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<JsonPlaceholderUserDto>();
        }
    }
}
