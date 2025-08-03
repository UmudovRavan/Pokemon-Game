using AutoMapper;
using PokemonAPI.Application.CustomExceptions;
using PokemonAPI.Contract.Dtos.Ability;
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
    public class AbilityService : GenericService<Ability, AbilityRequestDTO, AbilityResponseDTO>,IAbilityService
    {
        private readonly IAbilityRepository _abilityRepository;
        private readonly IMapper _mapper;
        public AbilityService(IAbilityRepository abilityRepository, IUnitOfWork unitOfWork, IMapper mapper)
            : base(abilityRepository, unitOfWork, mapper)
        {
            _abilityRepository = abilityRepository ?? throw new ArgumentNullException(nameof(abilityRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<AbilityResponseDTO>> GetAllWithPokemonsAsync()
        {
            var ability = await _abilityRepository.GetAllWithPokemonAsync();
            return _mapper.Map<IEnumerable<AbilityResponseDTO>>(ability);

        }

        public async Task<AbilityResponseDTO?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new RequestValidationException("Ability name cannot be null or empty.");
            }   
            var ability = await _abilityRepository.GetByNameAsync(name);
            if (ability == null)
            {
                throw new NotFoundException($"Ability with name '{name}' not found.");
            }
            return _mapper.Map<AbilityResponseDTO>(ability);

        }

        public async Task<IEnumerable<AbilityResponseDTO>> GetFilteredAsync(Func<Ability, bool> predicate)
        {
            if(predicate == null)
            {
                throw new RequestValidationException("Predicate cannot be null.");
            }
            var filter = await Task.Run(() => _abilityRepository.GetFiltered(predicate));
            return _mapper.Map<IEnumerable<AbilityResponseDTO>>(filter);
        }
    }
}
