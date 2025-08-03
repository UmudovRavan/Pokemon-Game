using Microsoft.EntityFrameworkCore;
using PokemonAPI.Domain.Entity;
using PokemonAPI.Domain.Repository;
using PokemonAPI.Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Persistance.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
     where TEntity : BaseEntity, new()
    {
        protected readonly DbContextPokemon _context;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(DbContextPokemon context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task<IQueryable<TEntity>> GetAllAsync()
        {
            return await Task.FromResult(_dbSet.AsQueryable());
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.Id == id);
        }



        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            _dbSet.Update(entity);
            return await Task.FromResult(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is null) return false;

            _dbSet.Remove(entity);
            return true;
        }
    }
}
