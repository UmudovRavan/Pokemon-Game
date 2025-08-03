using PokemonAPI.Contract.Dtos.Gym;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Services
{
    public class GymApiService
    {
        private readonly HttpClient _httpClient;

        public GymApiService()
        {
            _httpClient = new HttpClient();
            // API-nin lokal ünvanını burada təyin edirik
            _httpClient.BaseAddress = new Uri("http://localhost:5229/");
        }
            
        public async Task<GymResponseDTO?> GetGymByIdAsync(int gymId)
        {
            try
            {
                string requestUrl = $"api/gym/{gymId}";

                GymResponseDTO? gym = await _httpClient.GetFromJsonAsync<GymResponseDTO>(requestUrl);

                return gym;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API call to GetGymByIdAsync failed: {ex}");
                return null;
            }
        }

    }
}
