using PokemonAPI.WPF.UI.Dtos.Battle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Services
{
    public class BattleApiService
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "http://localhost:5229"; // API ünvanı

        public BattleApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<GymBattleResultDTO> ExecuteGymBattleAsync(int trainerId, int trainerPokemonId, int gymId)
        {
            var request = new ExecuteGymBattleRequestDTO
            {
                TrainerId = trainerId,
                TrainerPokemonId = trainerPokemonId,
                GymId = gymId
            };

            var response = await _httpClient.PostAsJsonAsync($"{ApiBaseUrl}/api/battle/gym", request);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new System.Exception($"API Error: {response.StatusCode} - {errorContent}");
            }

            var result = await response.Content.ReadFromJsonAsync<GymBattleResultDTO>();
            return result ?? new GymBattleResultDTO { Message = "Failed to parse API response." };
        }
    }
}
