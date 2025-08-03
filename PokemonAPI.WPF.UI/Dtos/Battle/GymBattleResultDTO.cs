using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.WPF.UI.Dtos.Battle
{
    public class GymBattleResultDTO
    {
        public bool IsWinner { get; set; }
        public string BadgeName { get; set; }
        public int ExperienceGained { get; set; }
        public List<string> Rewards { get; set; } = new();
        public string Message { get; set; }
    }
}
