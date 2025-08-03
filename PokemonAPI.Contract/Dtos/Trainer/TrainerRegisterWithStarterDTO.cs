using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Trainer
{
    public class TrainerRegisterWithStarterDTO
    {
        public string Name { get; set; }
        public string StarterType { get; set; } // "Fire", "Water", və ya "Grass" olacaq
    }
}
