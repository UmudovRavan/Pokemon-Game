using AutoMapper;
using Microsoft.Extensions.Logging;
using PokemonAPI.Application.Helpers;
using PokemonAPI.Contract.Dtos.Battle;
using PokemonAPI.Contract.Service;
using PokemonAPI.Domain.Entity;
using PokemonAPI.Domain.Enums;
using PokemonAPI.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Application.Service
{
    public class BattleService : GenericService<Battle, BattleRequestDTO, BattleResponseDTO>, IBattleService
    {
        private readonly IPokemonRepository _pokemonRepository;
        private readonly IBattleRepository _battleRepository;
        private readonly IGymRepository _gymRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly ILogger<BattleService> _logger;
        private readonly IMapper _mapper;
        public BattleService(ITrainerRepository trainerRepository,IPokemonRepository pokemonRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<BattleService> logger, IBattleRepository battleRepository,IGymRepository gymRepository)
            : base(pokemonRepository, unitOfWork, mapper)
        {
            _gymRepository = gymRepository;
            _trainerRepository = trainerRepository;
            _pokemonRepository = pokemonRepository;
            _logger = logger;
            _mapper = mapper;
            _battleRepository = battleRepository;
        }

        public async Task<string> ExecuteBattleAsync(int attackerPokemonId, int defenderPokemonId)
        {
            _logger.LogInformation("Pokémon {AttackerId} və {DefenderId} arasında döyüş icra edilir", attackerPokemonId, defenderPokemonId);

            var attacker = await _pokemonRepository.GetByIdAsync(attackerPokemonId);
            var defender = await _pokemonRepository.GetByIdAsync(defenderPokemonId);

            if (attacker == null || defender == null)
            {
                _logger.LogWarning("Döyüşçülərdən biri və ya hər ikisi tapılmadı.");
                return "Döyüşçülərdən biri və ya hər ikisi tapılmadı.";
            }

            var (isWinner, experienceGained, message) = BattleHelper.CalculateBattleOutcome(attacker, defender);


            var resultEnum = isWinner
              ? BattleResult.Trainer1Win
              : BattleResult.Trainer2Win;

            var battle = new Battle
            {
                AttackerId = attackerPokemonId,
                DefenderId = defenderPokemonId,
                WinnerId = isWinner ? attackerPokemonId : defenderPokemonId,
                BattleDate = DateTime.UtcNow,
                Result = resultEnum
            };

            await _battleRepository.AddAsync(battle);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Döyüş başa çatdı: {ResultMessage}", message);
            return message;
        }

        public async Task<GymBattleResultDTO> ExecuteGymBattleAsync(int trainerId, int trainerPokemonId, int gymId)
        {
            _logger.LogInformation("Təlimçi {TrainerId} üçün Gym {GymId} ilə döyüş icra edilir", trainerId, gymId);

            var trainerPokemon = await _pokemonRepository.GetByIdAsync(trainerPokemonId);
            var gym = await _gymRepository.GetByIdAsync(gymId);
            var gymLeaderPokemon = await _pokemonRepository.GetByIdAsync(gymId); // <== düzəliş burada

            if (trainerPokemon == null || gymLeaderPokemon == null || gym == null)
            {
                _logger.LogWarning("Gym və ya Pokémon məlumatları tapılmadı!");
                return new GymBattleResultDTO { IsWinner = false, Message = "Gym və ya Pokémon məlumatları tapılmadı!" };
            }
            var badge = gym.Badges.FirstOrDefault();


            var (isWinner, experienceGained, message) = BattleHelper.CalculateBattleOutcome(trainerPokemon, gymLeaderPokemon);
            var gymBattleResult = new GymBattleResultDTO
            {
                IsWinner = isWinner,
                BadgeName = isWinner ? gym.Name : null,
                ExperienceGained = experienceGained,
                Rewards = isWinner ? new List<string> { "Super Potion", "1000 Gold" } : new List<string>(),
                Message = isWinner ? $"{trainerPokemon.Name} Gym liderini məğlub etdi və {gym.Name} qazandı!" : "Gym döyüşü uduzuldu!"
            };

            if (isWinner && badge != null)
            {
                var trainer = await _trainerRepository.GetByIdAsync(trainerId);
                trainer.Badges.Add(badge);
                await _trainerRepository.UpdateAsync(trainer);
                await _unitOfWork.CompleteAsync();
            }

            _logger.LogInformation("Gym döyüş nəticəsi: {Message}", gymBattleResult.Message);
            return gymBattleResult;
        }


        public async Task<IEnumerable<BattleResponseDTO>> GetByTrainerIdAsync(int trainerId)
        {
            _logger.LogInformation("Döyüş ID {BattleId} ilə təlimçi məlumatları ilə əldə edilir", trainerId);
            var battle = await _battleRepository.GetByIdWithTrainersAsync(trainerId);
            return battle == null ? null : _mapper.Map<IEnumerable<BattleResponseDTO>>(battle);
        }


        public async Task<BattleResponseDTO?> GetWithTrainersAsync(int id)
        {
            _logger.LogInformation("Döyüş ID {BattleId} ilə təlimçi məlumatları ilə əldə edilir", id);
            var battle = await _battleRepository.GetByIdWithTrainersAsync(id);
            return battle == null ? null : _mapper.Map<BattleResponseDTO>(battle);
        }



    }
}
