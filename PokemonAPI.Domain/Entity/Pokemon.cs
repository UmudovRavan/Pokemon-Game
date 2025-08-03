using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Entity
{
    public class Pokemon : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int Level { get; set; } = 1;

        public int HP { get; set; } = 100;
        public int MaxHP { get; set; } = 100;

        public int Experience { get; set; } = 0;
        public int EvolutionLevel { get; set; } = 10;
        public string? ImagePath { get; set; }


        public int? EvolvesToId { get; set; }
        public Pokemon? EvolvesTo { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<Ability> Abilities { get; set; } = new List<Ability>();
        public ICollection<TrainerPokemon> TrainerPokemons { get; set; } = new List<TrainerPokemon>();


    }

}
