using PokemonAPI.Contract.Dtos.Gym;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface IGymService : IGenericService<Gym, GymRequestDTO, GymResponseDTO>
    {// Bütün Gym-ləri rozetlərlə birlikdə əldə etmək
        Task<IEnumerable<GymResponseDTO>> GetAllWithBadgesAsync();

        // Verilmiş ID ilə Gym-i rozetlərlə birlikdə əldə etmək
        Task<GymResponseDTO?> GetByIdWithBadgesAsync(int id);

        // Ada görə Gym əldə etmək
        Task<GymResponseDTO?> GetByNameAsync(string name);
    }
}
