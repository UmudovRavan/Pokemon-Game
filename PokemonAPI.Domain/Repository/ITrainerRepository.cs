using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    { // Təlimçini Pokémon-ları ilə birgə gətir
        Task<Trainer?> GetByIdWithPokemonsAsync(int id);

        // Rozeti olan bütün təlimçiləri gətir
        Task<IEnumerable<Trainer>> GetTrainersWithBadgesAsync();

        // E-mail unikal olub-olmadığını yoxla
        Task<bool> IsEmailUniqueAsync(string email);
    }
}
