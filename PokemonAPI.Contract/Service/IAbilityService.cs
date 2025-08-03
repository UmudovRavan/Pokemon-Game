using PokemonAPI.Contract.Dtos.Ability;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface IAbilityService : IGenericService<Ability, AbilityRequestDTO, AbilityResponseDTO>
    {
        Task<AbilityResponseDTO?> GetByNameAsync(string name);
        Task<IEnumerable<AbilityResponseDTO>> GetAllWithPokemonsAsync();
        Task<IEnumerable<AbilityResponseDTO>> GetFilteredAsync(Func<Ability, bool> predicate);
    }
}
