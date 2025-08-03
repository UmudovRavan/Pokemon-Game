using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Entity
{
    public class TournamentParticipant : BaseEntity
    {
        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; }

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }

        public bool IsWinner { get; set; }
        public int Score { get; set; }
    }
}
