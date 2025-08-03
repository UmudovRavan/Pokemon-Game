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
    public class PokemonRepository : GenericRepository<Pokemon>, IPokemonRepository
    {
        public PokemonRepository(DbContextPokemon context) : base(context)
        {
        }
        public async Task<Pokemon?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Pokemons
                .Include(p => p.Category)
                .Include(p => p.Abilities)
                .Include(p=>p.EvolvesTo)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<IEnumerable<Pokemon>> GetAllWithDetailsAsync()
        {
            return await _context.Pokemons
                .Include(p => p.Category)
                .Include(p => p.Abilities)
                .Include(p => p.EvolvesTo)
                .ToListAsync();
        }
        public async Task<Pokemon?> GetByNameAsync(string name)
        {
            return await _context.Pokemons
                .Include(p => p.Category)
                .Include(p => p.Abilities)
                .Include(p => p.EvolvesTo)
                .FirstOrDefaultAsync(p=>p.Name.ToLower() == name.ToLower());
        }
    }
}
