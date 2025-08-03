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
    public class BadgeRepository : GenericRepository<Badge>, IBadgeRepository
    {
        public BadgeRepository(DbContextPokemon context) : base(context)
        {
        }
        public async Task<IEnumerable<Badge>> GetAllByTrainerIdAsync(int trainerId)
        {
            return await _context.Badges
                .Include(a=>a.Gym)
                .Where(b => b.TrainerId == trainerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Badge>> GetAllWithGymsAsync()
        {
            return await _context.Badges
                .Include(b => b.Gym)
                .ToListAsync();
        }

        public async Task<Badge?> GetByIdWithTrainerAndGymAsync(int id)
        {
            return await  _context.Badges
                .Include(b => b.Trainer)
                .Include(b => b.Gym)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
