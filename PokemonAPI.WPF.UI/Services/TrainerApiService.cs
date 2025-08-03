using PokemonAPI.WPF.UI.Dtos.Trainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Services
{
    public class TrainerApiService
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "http://localhost:5229";
        public TrainerApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<TrainerResponseDTO> RegisterTrainerAsync(string name, string starterType)
        {
            var requestDto = new TrainerRegisterWithStarterDTO
            {
                Name = name,
                StarterType = starterType
            };

            var content = new StringContent(JsonSerializer.Serialize(requestDto), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{ApiBaseUrl}/api/trainer/register-with-starter", content);

            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadFromJsonAsync<TrainerResponseDTO>();
            return responseContent;
        }
    }
}
