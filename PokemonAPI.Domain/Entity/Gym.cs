using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Entity
{
    public class Gym : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int? LeaderId { get; set; }
        public Trainer? Leader { get; set; }
        public ICollection<Badge> Badges { get; set; } = new List<Badge>();
    }
}
