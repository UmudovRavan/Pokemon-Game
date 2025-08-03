using Microsoft.EntityFrameworkCore;
using PokemonAPI.Domain.Entity;
using PokemonAPI.Domain.Repository;
using PokemonAPI.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Persistance.Repository
{
    public class AbilityRepository : GenericRepository<Ability>, IAbilityRepository
    {
        public AbilityRepository(DbContextPokemon context) : base(context)
        {
        }

        public async Task<IEnumerable<Ability>> GetAllWithPokemonAsync()
        {
            return await _context.Abilities
                .Include(a => a.Pokemons)
                .ToListAsync();
        }

        public async Task<Ability?> GetByNameAsync(string name)
        {
            return await _context.Abilities
                .FirstOrDefaultAsync(a => a.Name == name);
        }

        public async Task<IEnumerable<Ability>> GetFiltered(Func<Ability, bool> predicate)
        {
            return _context.Abilities.Where(predicate).ToList();
        }
    }
}
