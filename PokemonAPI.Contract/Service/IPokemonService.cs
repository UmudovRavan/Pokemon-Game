using PokemonAPI.Contract.Dtos.Pokemon;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface IPokemonService : IGenericService<Pokemon, PokemonRequestDTO, PokemonResponseDTO>
    {
        Task<PokemonResponseDTO?> GetPokemonByIdAsync(int id);
        Task<IEnumerable<PokemonResponseDTO>> GetAllPokemonsAsync();
        Task<PokemonResponseDTO?> GetPokemonByNameAsync(string name);
    }
}
