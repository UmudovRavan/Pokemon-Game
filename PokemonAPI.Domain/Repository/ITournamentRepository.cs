using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface ITournamentRepository : IGenericRepository<Tournament>
    {
        Task<Tournament?> GetByIdWithParticipantsAsync(int id);
        Task<IEnumerable<Tournament>> GetFilteredAsync(Expression<Func<Tournament, bool>> predicate);

    }
}
