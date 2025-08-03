using PokemonAPI.WPF.UI.Dtos.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Services
{
    public class CategoryApiService
    {
        private readonly HttpClient _httpClient;
        public CategoryApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5229") // Adjust the base address as needed
            };
        }
        public async Task<List<CategoryResponseDTO>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CategoryResponseDTO>>("Category");
        }

        public async Task<CategoryResponseDTO> CreateAsync(CategoryRequestDTO dto)
        { 
            var response = await _httpClient.PostAsJsonAsync("Category", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CategoryResponseDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Category/{id}");
            return response.IsSuccessStatusCode;
        }

    }
}
