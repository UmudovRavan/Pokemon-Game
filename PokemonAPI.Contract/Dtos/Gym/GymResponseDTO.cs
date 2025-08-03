using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Gym
{
    public class GymResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int? LeaderId { get; set; }
        public List<string> BadgesNames { get; set; } = new();
    }

}
