using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Dtos.Tournament
{
    public record TournamentResponseDTO(int Id, string Name, string Location, DateTime StartDate, List<string> Rules);
}
