using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Domain.Repository
{
    public interface IPokemonRepository : IGenericRepository<Pokemon>
    {
        
            Task<Pokemon?> GetByIdWithDetailsAsync(int id);
            Task<IEnumerable<Pokemon>> GetAllWithDetailsAsync();
            Task<Pokemon?> GetByNameAsync(string name);
        
    }
}
