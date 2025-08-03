using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Entity
{
    public class Tournament : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public ICollection<TournamentParticipant> Participants { get; set; } = new List<TournamentParticipant>();
    }
}
