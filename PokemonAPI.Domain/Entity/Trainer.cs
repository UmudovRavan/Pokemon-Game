using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Entity
{
    public class Trainer : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public ICollection<TrainerPokemon> TrainerPokemons { get; set; } = new List<TrainerPokemon>();
        public ICollection<Badge> Badges { get; set; } = new List<Badge>();
        public ICollection<Gym> LedGyms { get; set; } = new List<Gym>();
    }
}
