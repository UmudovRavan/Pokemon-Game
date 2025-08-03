using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Enums
{
    public enum BattleResult
    {
        Pending = 0,
        Trainer1Win = 1,
        Trainer2Win = 2,
        Draw = 3
    }
}
