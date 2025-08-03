using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface IAbilityRepository : IGenericRepository<Ability>
    {
        Task<Ability?> GetByNameAsync(string name);
        Task<IEnumerable<Ability>> GetAllWithPokemonAsync();
        Task<IEnumerable<Ability>> GetFiltered(Func<Ability, bool> predicate);
    }
}
