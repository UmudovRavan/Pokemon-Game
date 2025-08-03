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
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(DbContextPokemon context) : base(context) { }

        public async Task<Trainer?> GetByIdWithPokemonsAsync(int id)
        {
            return await _context.Trainers
                .Include(t => t.TrainerPokemons)
                .ThenInclude(tp => tp.Pokemon)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Trainer>> GetTrainersWithBadgesAsync()
        {
            return await _context.Trainers
                .Include(t => t.Badges)
                .Where(t => t.Badges.Any())
                .ToListAsync();
        }

        public async Task<bool> IsEmailUniqueAsync(string email)
        {
            return await _context.Trainers
                .AnyAsync(t => t.Email.ToLower() == email.ToLower());
        }
    }
}
