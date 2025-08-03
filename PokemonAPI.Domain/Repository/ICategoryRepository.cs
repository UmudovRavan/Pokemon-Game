using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        // Verilmiş ada əsasən kateqoriyanı tap və qaytar
        Task<Category?> GetByNameAsync(string name);

        // Bütün kateqoriyaları və onlara aid olan Pokémon-ları birlikdə gətir
        Task<IEnumerable<Category>> GetAllWithPokemonsAsync();

        // Şərtə uyğun olan kateqoriyaları filtrləyib gətir
        Task<IEnumerable<Category>> GetFilteredAsync(Func<Category, bool> predicate);   
    }
}
