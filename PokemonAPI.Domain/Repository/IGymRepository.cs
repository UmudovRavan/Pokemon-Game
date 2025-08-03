using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface IGymRepository : IGenericRepository<Gym>
    {
        // Verilmiş ID-yə əsasən Gym-i və ona aid Badge-ləri birlikdə gətir
        Task<Gym?> GetByIdWithBadgesAsync(int id);

        // Bütün Gym-ləri və onlara aid Badge-ləri birlikdə gətir
        Task<IEnumerable<Gym>> GetAllWithBadgesAsync();

        // Verilmiş ada əsasən Gym tap
        Task<Gym?> GetByNameAsync(string name);
    }
}
