using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Battle
{
    public record BattleResponseDTO(int Id, int AttackerId, string AttackerName, int DefenderId, string DefenderName, int WinnerId, string WinnerName, DateTime BattleDate, string Result);
}
