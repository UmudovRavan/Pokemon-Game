using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Trainer
{
    public record TrainerResponseDTO(int Id, string Name, string Email);
}
