using AutoMapper;
using PokemonAPI.Application.CustomExceptions;
using PokemonAPI.Contract.Dtos.Badge;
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
    public class BadgeService : GenericService<Badge, BadgeRequestDTO, BadgeResponseDTO>, IBadgeService
    {
        private readonly IBadgeRepository _badgeRepository;
        private readonly IMapper _mapper;
        public BadgeService(IBadgeRepository badgeRepository, IUnitOfWork unitOfWork, IMapper mapper)
            : base(badgeRepository, unitOfWork, mapper)
        {
            _badgeRepository = badgeRepository ?? throw new ArgumentNullException(nameof(badgeRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Task<IEnumerable<BadgeResponseDTO>> GetAllForGymAsync(int gymId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<BadgeResponseDTO>> GetAllForTrainerAsync()
        {
            var badges = await _badgeRepository.GetAllWithGymsAsync();
            return _mapper.Map<IEnumerable<BadgeResponseDTO>>(badges);
        }

        public async Task<BadgeResponseDTO?> GetWithTrainerAndGymAsync(int id)
        {
            if(id <= 0)
            {
                throw new RequestValidationException("Invalid badge ID");
            }
            var badge = await _badgeRepository.GetByIdWithTrainerAndGymAsync(id);
            return _mapper.Map<BadgeResponseDTO>(badge);
        }
    }
}
