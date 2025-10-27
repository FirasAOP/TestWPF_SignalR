using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TestWPF.Models;

namespace TestWPF.Services
{
    public class ApiService
    {
        private readonly HttpClient _client = new HttpClient();

        public async Task<List<Album>> GetAlbumsAsync()
        {
            var response = await _client.GetAsync("https://jsonplaceholder.typicode.com/albums");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Album>>(json)!;
        }
    }
}
