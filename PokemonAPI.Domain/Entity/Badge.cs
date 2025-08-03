using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Entity
{
    public class Badge : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int GymId { get; set; }
        public Gym Gym { get; set; } = null!;

        public int TrainerId { get; set; }

        public Trainer Trainer { get; set; } = null!;
    }
}
