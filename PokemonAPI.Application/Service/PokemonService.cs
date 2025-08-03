using AutoMapper;
using Microsoft.Extensions.Logging;
using PokemonAPI.Contract.Dtos.Pokemon;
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
    public class PokemonService : GenericService<Pokemon, PokemonRequestDTO, PokemonResponseDTO>, IPokemonService
    {
        private readonly IPokemonRepository _pokemonRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PokemonService> _logger;
        public PokemonService(IPokemonRepository pokemonRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<PokemonService> logger)
            : base(pokemonRepository, unitOfWork, mapper)
        {
            _pokemonRepository = pokemonRepository ?? throw new ArgumentNullException(nameof(pokemonRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task<IEnumerable<PokemonResponseDTO>> GetAllPokemonsAsync()
        {
            _logger.LogInformation("Fetching all Pokémon");
            var pokemons = await _pokemonRepository.GetAllAsync();
            var response = _mapper.Map<IEnumerable<PokemonResponseDTO>>(pokemons);
            return response;

        }

        public async Task<PokemonResponseDTO?> GetPokemonByIdAsync(int id)
        {
            _logger.LogInformation("Fetching Pokémon with ID: {Id}", id);
            var pokemon = await _pokemonRepository.GetByIdAsync(id);
            if (pokemon == null)
            {
                _logger.LogWarning("Pokémon with ID {Id} not found", id);
                return null;
            }
            var response = _mapper.Map<PokemonResponseDTO>(pokemon);
            return response;
        }

        public async Task<PokemonResponseDTO?> GetPokemonByNameAsync(string name)
        {
            var pokemon = await      _pokemonRepository.GetByNameAsync(name);
            if (pokemon == null)
            {
                _logger.LogWarning("Pokémon with name {Name} not found", name);
                return null;
            }
            var response = _mapper.Map<PokemonResponseDTO>(pokemon);
            return response;
        }
    }
}
