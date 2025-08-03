using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Contract.Service
{
    public interface IGenericService<TEntity, TRequestDTO, TResponseDto>
        where TEntity : BaseEntity,new()
        where TRequestDTO : class
        where TResponseDto : class
    {
        Task<IEnumerable<TResponseDto>> GetAllAsync();
        Task<TResponseDto?> GetByIdAsync(int id);
        Task<TResponseDto> AddAsync(TRequestDTO requestDto);
        Task<TResponseDto> UpdateAsync(TRequestDTO requestDto);
        Task<bool> DeleteAsync(int id);
    }
}
