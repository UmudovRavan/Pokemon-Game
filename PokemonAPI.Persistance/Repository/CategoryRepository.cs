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
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(DbContextPokemon context) : base(context)
        {
        }
        public async Task<IEnumerable<Category>> GetAllWithPokemonsAsync()
        {
            return await _context.Categories.Include(c => c.Pokemons).ToListAsync();
        }

        public async Task<Category?> GetByNameAsync(string name)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
        }

        public async Task<IEnumerable<Category>> GetFilteredAsync(Func<Category, bool> predicate)
        {
            return _context.Categories
                .Where(predicate)
                .ToList();
        }
    }
}
