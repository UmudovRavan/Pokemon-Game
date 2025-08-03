using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Dtos.Battle
{
    public class ExecuteGymBattleRequestDTO
    {
        public int TrainerId { get; set; }
        public int TrainerPokemonId { get; set; }
        public int GymId { get; set; }
    }
}
