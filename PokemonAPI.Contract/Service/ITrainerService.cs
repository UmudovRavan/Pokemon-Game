using PokemonAPI.Contract.Dtos.Trainer;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface ITrainerService:IGenericService<Trainer, TrainerRequestDTO, TrainerResponseDTO>
    {
        // Pokémon-ları ilə birlikdə bir təlimçi gətir
        Task<TrainerResponseDTO?> GetTrainerWithPokemonsAsync(int trainerId);

        // Rozeti olan təlimçiləri gətir
        Task<IEnumerable<TrainerResponseDTO>> GetTrainersWithBadgesAsync();

        // E-mail unikaldırmı?
        Task<bool> IsEmailUniqueAsync(string email);
        Task<TrainerResponseDTO> RegisterWithStarterAsync(TrainerRegisterWithStarterDTO dto);
    }
}
