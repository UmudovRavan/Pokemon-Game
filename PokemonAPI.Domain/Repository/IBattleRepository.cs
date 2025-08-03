using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface IBattleRepository : IGenericRepository<Battle>
    {
        // Verilmiş ID-yə əsasən Battle-i və ona bağlı olan Trainer-ləri birlikdə gətir
        Task<Battle?> GetByIdWithTrainersAsync(int id);

        // Verilmiş Trainer ID-ə görə həmin trainer-in iştirak etdiyi bütün döyüşləri gətir
        Task<IEnumerable<Battle>> GetAllByTrainerIdAsync(int trainerId);

        // Ən son baş tutmuş döyüşlərdən verilən sayda gətir (ən yenilərini)
        Task<IEnumerable<Battle>> GetRecentBattlesAsync(int count);
    }
}
