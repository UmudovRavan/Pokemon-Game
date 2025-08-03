using AutoMapper;
using Microsoft.Extensions.Logging;
using PokemonAPI.Contract.Dtos.Gym;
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
    public class GymService : GenericService<Gym, GymRequestDTO, GymResponseDTO>, IGymService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GymService> _logger;
        private readonly IGymRepository _gymRepository;
        public GymService(IGymRepository gymRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<GymService> logger)
            : base(gymRepository, unitOfWork, mapper)
        {
            _gymRepository = gymRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<GymResponseDTO>> GetAllWithBadgesAsync()
        {
            _logger.LogInformation("Bütün Gym-lər rozetlərlə birlikdə əldə edilir");
            var gyms = await _gymRepository.GetAllWithBadgesAsync();
            return _mapper.Map<IEnumerable<GymResponseDTO>>(gyms);
        }

        public async Task<GymResponseDTO?> GetByIdWithBadgesAsync(int id)
        {
            _logger.LogInformation("ID {Id} ilə Gym rozetlərlə birlikdə əldə edilir", id);
            var gym = await _gymRepository.GetByIdWithBadgesAsync(id);
            return gym == null ? null : _mapper.Map<GymResponseDTO>(gym);
        }

        public async Task<GymResponseDTO?> GetByNameAsync(string name)
        {
            _logger.LogInformation("Adı {Name} olan Gym əldə edilir", name);
            var gym = await _gymRepository.GetByNameAsync(name);
            return gym == null ? null : _mapper.Map<GymResponseDTO>(gym);
        }
    }
}
