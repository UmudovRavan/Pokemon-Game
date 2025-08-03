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
    public class BattleRepository : GenericRepository<Battle>, IBattleRepository
    {
        public BattleRepository(DbContextPokemon context) : base(context) { }
        public async Task<IEnumerable<Battle>> GetAllByTrainerIdAsync(int trainerId)
        {
            return await _context.Battles
                .Where(b => b.AttackerId == trainerId || b.DefenderId == trainerId  )
                .ToListAsync();
        }

        public Task<Battle?> GetByIdWithTrainersAsync(int id)
        {
            return _context.Battles
                .Include(b => b.Attacker)
                .Include(b => b.Defender)
                .Include(b => b.Winner)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Battle>> GetRecentBattlesAsync(int count)
        {
            return await _context.Battles
                .OrderByDescending(b => b.BattleDate)
                .Take(count)
                .ToListAsync();
        }
    }
}
