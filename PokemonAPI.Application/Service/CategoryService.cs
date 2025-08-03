using AutoMapper;
using Microsoft.Extensions.Logging;
using PokemonAPI.Contract.Dtos.Category;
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
    public class CategoryService : GenericService<Category, CategoryRequestDTO, CategoryResponseDTO>, ICategoryService
    {
        public IUnitOfWork _unitOfWork;
        public ILogger<CategoryService> _logger;
        public IMapper _mapper; 
        public ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<CategoryService> logger)
            : base(categoryRepository, unitOfWork, mapper)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<CategoryResponseDTO>> GetAllWithPokemonsAsync()
        {
            _logger.LogInformation("Bütün kateqoriyalar Pokémon-larla birlikdə əldə edilir");
            var categories = await _categoryRepository.GetAllWithPokemonsAsync();
            return _mapper.Map<IEnumerable<CategoryResponseDTO>>(categories);
        }

        public async Task<CategoryResponseDTO?> GetByNameAsync(string name)
        {
            _logger.LogInformation("Adı {Name} olan kateqoriya əldə edilir", name);
            var category = await _categoryRepository.GetByNameAsync(name);
            return category == null ? null : _mapper.Map<CategoryResponseDTO>(category);
        }

        public async Task<IEnumerable<CategoryResponseDTO>> GetFilteredAsync(Func<Category, bool> predicate)
        {
            _logger.LogInformation("Filtrlənmiş kateqoriyalar əldə edilir");
            var categories = await _categoryRepository.GetFilteredAsync(predicate);
            return _mapper.Map<IEnumerable<CategoryResponseDTO>>(categories);
        }
    }
}
