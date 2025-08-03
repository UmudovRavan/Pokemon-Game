using PokemonAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Entity
{
    public class Battle : BaseEntity
    {
        public int AttackerId { get; set; }
        public Trainer Attacker { get; set; } = null!;
        public int DefenderId { get; set; }
        public Trainer Defender { get; set; } = null!;
        public int WinnerId { get; set; }
        public Trainer Winner { get; set; } = null!;
        public DateTime BattleDate { get; set; } = DateTime.UtcNow;
        public BattleResult Result { get; set; } = BattleResult.Pending;
    }
}
