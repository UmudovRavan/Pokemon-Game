using PokemonAPI.Contract.Dtos.Battle;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface IBattleService : IGenericService<Battle, BattleRequestDTO, BattleResponseDTO>
    {
        //Verilmis ID ile doyus ve telimci melumatlarini alir
        Task<BattleResponseDTO?> GetWithTrainersAsync(int id);
        //Mueyyen bir telimcinin butun doyuslerini alir
        Task<IEnumerable<BattleResponseDTO>> GetByTrainerIdAsync(int trainerId);
        
        //Doyus icra edir
        Task<string> ExecuteBattleAsync(int attackerPokemonId, int defenderPokemonId);
        //Gym lideri ile doyus icra edir
        Task<GymBattleResultDTO> ExecuteGymBattleAsync(int trainerId, int trainerPokemonId, int gymId);

    }
}
