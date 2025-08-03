    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Badge
{
    public record BadgeRequestDTO(string Name, string Description, int GymId, int TrainerId);
}
