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
    public class GymRepository : GenericRepository<Gym>, IGymRepository
    {
        public GymRepository(DbContextPokemon context) : base(context)
        {
        }
        public async Task<IEnumerable<Gym>> GetAllWithBadgesAsync()
        {
            return await _context.Gyms
                .Include(g => g.Badges)
                .ToListAsync();
        }

        public Task<Gym?> GetByIdWithBadgesAsync(int id)
        {
            return _context.Gyms
                .Include(g => g.Badges)
                .FirstOrDefaultAsync(g => g.Id == id);  
        }

        public async Task<Gym?> GetByNameAsync(string name)
        {
            return await _context.Gyms
                .FirstOrDefaultAsync(g => g.Name == name);
        }
    }
}
