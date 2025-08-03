using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Application.Helpers
{
    public static class BattleHelper
    {
        public static (bool IsWinner, int ExperienceGained, string Message) CalculateBattleOutcome(Pokemon attacker, Pokemon defender)
        {

            bool isWinner = attacker.HP > defender.HP;
            int experienceGained = isWinner ? 100 : 50;
            string message = isWinner ? $"{attacker.Name} {defender.Name}-i məğlub etdi!" : $"{defender.Name} qalib gəldi!";
            return (isWinner, experienceGained, message);
        }
    }
}
