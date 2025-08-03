using AutoMapper;
using Microsoft.Extensions.Logging;
using PokemonAPI.Contract.Dtos.Trainer;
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

    public class TrainerService : GenericService<Trainer, TrainerRequestDTO, TrainerResponseDTO>, ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<TrainerService> _logger;
        private readonly ICategoryRepository _categoryRepository;

        public TrainerService(
            ITrainerRepository trainerRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<TrainerService> logger,
            ICategoryRepository categoryRepository)
            : base(trainerRepository, unitOfWork, mapper)
        {
            _trainerRepository = trainerRepository ?? throw new ArgumentNullException(nameof(trainerRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        }

        public async Task<IEnumerable<TrainerResponseDTO>> GetTrainersWithBadgesAsync()
        {
            _logger.LogInformation("Rozeti olan təlimçilər yüklənir...");
            var trainers = await _trainerRepository.GetTrainersWithBadgesAsync();
            _logger.LogInformation("{Count} təlimçi tapıldı", trainers.Count());
            return _mapper.Map<IEnumerable<TrainerResponseDTO>>(trainers);
        }

        public async Task<TrainerResponseDTO?> GetTrainerWithPokemonsAsync(int trainerId)
        {
            _logger.LogInformation("Təlimçi ID={TrainerId} Pokémon-ları ilə birlikdə yüklənir", trainerId);
            var trainer = await _trainerRepository.GetByIdWithPokemonsAsync(trainerId);
            if (trainer == null)
            {
                _logger.LogWarning("Təlimçi tapılmadı: {TrainerId}", trainerId);
                return null;
            }
            return _mapper.Map<TrainerResponseDTO>(trainer);
        }

        public async Task<bool> IsEmailUniqueAsync(string email)
        {
            _logger.LogInformation("Təlimçi üçün e-mail uyğunluğu yoxlanılır: {Email}", email);
            var result = await _trainerRepository.IsEmailUniqueAsync(email);
            if (!result)
                _logger.LogWarning("E-mail artıq istifadə olunub: {Email}", email);
            else
                _logger.LogInformation("E-mail uyğundur: {Email}", email);

            return result;
        }

        public async Task<TrainerResponseDTO> RegisterWithStarterAsync(TrainerRegisterWithStarterDTO dto)
        {
            _logger.LogInformation("Yeni təlimçi '{Name}' başlanğıc Pokémon '{StarterType}' ilə qeydiyyatdan keçir", dto.Name, dto.StarterType);

            // DÜZƏLİŞ: Repozitoriyadan qayıdan siyahıdan ilk elementi götürürük.
            var starterCategoryList = await _categoryRepository.GetFilteredAsync(c => c.Name == dto.StarterType);
            var starterCategory = starterCategoryList.FirstOrDefault(); // Siyahıdan ilk elementi seçirik

            if (starterCategory == null)
            {
                throw new InvalidOperationException($"'{dto.StarterType}' adlı kateqoriya bazada tapılmadı. Zəhmət olmasa, Categories cədvəlini yoxlayın.");
            }

            var trainer = new Trainer
            {
                Name = dto.Name,
                Email = $"{dto.Name.ToLower().Replace(" ", "")}@pokemon.com"
            };

            var pokemon = new Pokemon();
            var random = new Random();

            switch (dto.StarterType.ToLower())
            {
                case "fire":
                    pokemon.Name = "Charmander";
                    break;
                case "water":
                    pokemon.Name = "Squirtle";
                    break;
                case "grass":
                    pokemon.Name = "Bulbasaur";
                    break;
                default:
                    throw new ArgumentException("Invalid starter type specified.");
            }

            pokemon.HP = random.Next(45, 61);
            pokemon.Category = starterCategory; // İndi bu sətir düzgün işləyəcək

            trainer.TrainerPokemons.Add(new TrainerPokemon
            {
                Pokemon = pokemon,
                Trainer = trainer,
                CaughtDate = DateTime.UtcNow
            });

            await _trainerRepository.AddAsync(trainer);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Təlimçi '{Name}' ID={TrainerId} ilə uğurla yaradıldı", trainer.Name, trainer.Id);

            return _mapper.Map<TrainerResponseDTO>(trainer);
        }
    }
}
