using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Battle
{
    public record GymBattleResultDTO
    {
        public bool IsWinner { get; init; }
        public string BadgeName { get; init; }
        public int ExperienceGained { get; init; }
        public List<string> Rewards { get; init; }
        public string Message { get; init; }
    }
}
