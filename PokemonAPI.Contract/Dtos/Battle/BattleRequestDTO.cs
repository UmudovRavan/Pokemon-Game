using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Battle
{
    public record BattleRequestDTO(int AttackerId, int DefenderId, int WinnerId, DateTime BattleDate, string Result);
}
