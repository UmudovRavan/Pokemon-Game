using PokemonAPI.Contract.Dtos.Tournament;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface ITournamentService : IGenericService<Tournament, TournamentRequestDTO, TournamentResponseDTO>
    {
        // Gələcəkdə baş tutacaq turnirləri gətir
        Task<IEnumerable<TournamentResponseDTO>> GetUpcomingTournamentsAsync();

        // Müəyyən lokasiyada baş tutacaq turnirləri gətir
        Task<IEnumerable<TournamentResponseDTO>> GetTournamentsByLocationAsync(string location);

        // Təlimçi bu turnirdə artıq iştirak edir?
        Task<bool> IsTrainerEligibleForTournamentAsync(int trainerId, int tournamentId);

    }
}
