using PokemonAPI.Contract.Dtos.Category;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface ICategoryService : IGenericService<Category, CategoryRequestDTO, CategoryResponseDTO>
    { // Bütün kateqoriyaları Pokémon-larla birlikdə əldə etmək
        Task<IEnumerable<CategoryResponseDTO>> GetAllWithPokemonsAsync();

        // Adına görə kateqoriya əldə etmək
        Task<CategoryResponseDTO?> GetByNameAsync(string name);

        // Filtrlənmiş kateqoriyaları əldə etmək
        Task<IEnumerable<CategoryResponseDTO>> GetFilteredAsync(Func<Category, bool> predicate);
                
    }
}
