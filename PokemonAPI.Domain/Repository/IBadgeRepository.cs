using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface IBadgeRepository : IGenericRepository<Badge>
    {
        // Verilmiş ID-yə əsasən Badge-i gətir və ona bağlı olan Trainer və Gym məlumatlarını da yüklə
        Task<Badge?> GetByIdWithTrainerAndGymAsync(int id);

        // Verilmiş Trainer ID-ə görə ona aid bütün Badge-ləri gətir
        Task<IEnumerable<Badge>> GetAllByTrainerIdAsync(int trainerId);

        // Bütün Badge-ləri və onlara aid olan Gym məlumatlarını birlikdə gətir
        Task<IEnumerable<Badge>> GetAllWithGymsAsync();
    }
}
