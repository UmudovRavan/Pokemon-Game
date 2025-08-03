using AutoMapper;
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
    public class GenericService<TEntity, TRequestDTO, TResponseDTO> : IGenericService<TEntity, TRequestDTO, TResponseDTO>
        where TEntity : BaseEntity, new()
        where TRequestDTO : class
        where TResponseDTO : class
    {

        protected readonly IGenericRepository<TEntity> _repository;
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IMapper _mapper;
        private IPokemonRepository pokemonRepository;

        public GenericService(IGenericRepository<TEntity> repository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public GenericService(IPokemonRepository pokemonRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.pokemonRepository = pokemonRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TResponseDTO> AddAsync(TRequestDTO requestDto)
        {
            var entities = _mapper.Map<TEntity>(requestDto);
            await _repository.AddAsync(entities);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<TResponseDTO>(entities);
        }

        public async Task<bool> DeleteAsync(int id)
        {
             var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return false;
            var result = await _repository.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();
            return result;
        }

        public async Task<IEnumerable<TResponseDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TResponseDTO>>(entities);
        }

        public async Task<TResponseDTO?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<TResponseDTO>(entity);
        }

        public async Task<TResponseDTO> UpdateAsync(TRequestDTO requestDto)
        {
            var entity = _mapper.Map<TEntity>(requestDto);
            _repository.UpdateAsync(entity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<TResponseDTO>(entity);
        }
    }
}
