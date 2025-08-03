using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Pokemon
{
    public record PokemonRequestDTO(
         string Name,
         int Level,
         int HP,
         int MaxHP,
         int Experience,
         int EvolutionLevel,
         string? ImagePath,
         int? EvolvesToId,
         int CategoryId,
         List<int> AbilityIds
     );
}
