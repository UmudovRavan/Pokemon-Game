using AutoMapper;
using Microsoft.Extensions.Logging;
using PokemonAPI.Contract.Dtos.Tournament;
using PokemonAPI.Contract.Service;
using PokemonAPI.Domain.Entity;
using PokemonAPI.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Application.Service
{
    public class TournamentService : GenericService<Tournament, TournamentRequestDTO, TournamentResponseDTO>, ITournamentService
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TournamentService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public TournamentService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<TournamentService> logger,ITournamentRepository tournamentRepository)
            : base(tournamentRepository, unitOfWork, mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _tournamentRepository = tournamentRepository;
            _logger = logger;
        }
        public async Task<IEnumerable<TournamentResponseDTO>> GetTournamentsByLocationAsync(string location)
        {
            _logger.LogInformation("'{Location}' üçün turnirlər yüklənir", location);
            var tournaments =await _tournamentRepository.GetFilteredAsync(t => t.Location.ToLower() == location.ToLower());
            _logger.LogInformation("{Count} turnir tapıldı {Location} üçün", tournaments.Count(), location);
            return _mapper.Map<IEnumerable<TournamentResponseDTO>>(tournaments);
        }

        public async Task<IEnumerable<TournamentResponseDTO>> GetUpcomingTournamentsAsync()
        {
            _logger.LogInformation("Gələcək turnirlər yüklənir...");
            var tournaments = await _tournamentRepository.GetFilteredAsync(t => t.StartDate > DateTime.Now);

            _logger.LogInformation("{Count} turnir tapıldı", tournaments.Count());
            return _mapper.Map<IEnumerable<TournamentResponseDTO>>(tournaments);

        }

        public async Task<bool> IsTrainerEligibleForTournamentAsync(int trainerId, int tournamentId)
        {
            _logger.LogInformation("Təlimçi {TrainerId} turnir {TournamentId} üçün yoxlanılır", trainerId, tournamentId);
            var tournament = await _tournamentRepository.GetByIdWithParticipantsAsync(tournamentId);
            if (tournament == null)
            {
                _logger.LogWarning("Turnir tapılmadı: {TournamentId}", tournamentId);
                return false;
            }
            var exists = tournament.Participants.Any(p => p.TrainerId == trainerId);
            if (exists)
                _logger.LogWarning("Təlimçi {TrainerId} artıq bu turnirdə iştirak edir", trainerId);
            else
                _logger.LogInformation("Təlimçi {TrainerId} turnirə qəbul oluna bilər", trainerId);

            return !exists;
        }
    }
}
