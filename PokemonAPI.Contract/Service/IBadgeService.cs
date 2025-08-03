using PokemonAPI.Contract.Dtos.Badge;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface IBadgeService : IGenericService<Badge, BadgeRequestDTO, BadgeResponseDTO>
    {
        Task<BadgeResponseDTO?> GetWithTrainerAndGymAsync(int id);
        Task<IEnumerable<BadgeResponseDTO>> GetAllForTrainerAsync();
        Task<IEnumerable<BadgeResponseDTO>> GetAllForGymAsync(int gymId);
    }
}
