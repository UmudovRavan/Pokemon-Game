using Microsoft.EntityFrameworkCore;
using PokemonAPI.Domain.Entity;
using PokemonAPI.Domain.Repository;
using PokemonAPI.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Persistance.Repository
{
    public class TournamentRepository : GenericRepository<Tournament>, ITournamentRepository
    {
        public TournamentRepository(DbContextPokemon context) : base(context)
        {
        }

        public async Task<Tournament?> GetByIdWithParticipantsAsync(int id)
        {
            return await _context.Tournaments
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Tournament>> GetFilteredAsync(Expression<Func<Tournament, bool>> predicate)
        {
            return await _context.Tournaments
                .Where(predicate)
                .ToListAsync();
        }
    }
}
