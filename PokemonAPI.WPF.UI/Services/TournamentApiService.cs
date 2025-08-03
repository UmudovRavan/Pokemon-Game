using PokemonAPI.Contract.Dtos.Gym;
using PokemonAPI.Contract.Dtos.Tournament;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Services
{
    public class TournamentApiService
    {
        private readonly HttpClient _httpClient;
        // API ünvanını öz proyektinizə uyğun dəyişin
        private const string ApiBaseUrl = "http://localhost:5229";

        public TournamentApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5229/");
        }

        public async Task<GymResponseDTO> GetGymByIdAsync(int gymId)
        {
            try
            {
                // API endpoint-i öz proyektinizə uyğunlaşdırın. Məsələn: "api/gyms/1"
                string requestUrl = $"api/gyms/{gymId}";

                // API-ya GET sorğusu göndər və cavabı DTO-ya çevir
                GymResponseDTO gym = await _httpClient.GetFromJsonAsync<GymResponseDTO>(requestUrl);

                return gym;
            }
            catch (HttpRequestException e)
            {
                // Xətanı qeyd etmək və ya emal etmək üçün
                Console.WriteLine($"Request error: {e.Message}");
                return null;
            }
        }
        public async Task<List<TournamentResponseDTO>> GetUpcomingTournamentsAsync()
        {
            // API-dəki /api/tournament/upcoming endpoint-inə sorğu göndərir
            var response = await _httpClient.GetAsync($"{ApiBaseUrl}/api/tournament/upcoming");
            response.EnsureSuccessStatusCode();

            var tournaments = await response.Content.ReadFromJsonAsync<List<TournamentResponseDTO>>();
            return tournaments ?? new List<TournamentResponseDTO>();
        }
    }
}
