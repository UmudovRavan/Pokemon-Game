using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Category
{
    public record CategoryResponseDTO(int Id, string Name, string Description);
}
