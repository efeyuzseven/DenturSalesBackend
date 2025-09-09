using D1Tech.Dentur.Entities.Concretes;
using D1Tech.Dentur.Service.Services.Concretes;
using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Dentur.Shared.Services;
using D1Tech.Core.Entities.Abstracts;
using D1Tech.Core.Repositories;
using D1Tech.Core.Services;
using D1Tech.Core.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace D1Tech.Dentur.Service.Services
{

    public class GenericService<TEntity, TDto, TIdentification> : IGenericService<TEntity, TDto, TIdentification>
        where TEntity : class, IEntity, new()
        where TDto : class, IDTO, new()
    {
        protected readonly IUnitOfWork _unitOfWork;

        protected readonly IGenericRepository<TEntity, TIdentification> _genericRepository;
        protected readonly ISharedIdentityService _sharedIdentityService;
        protected ILogger _logger;
        private IUnitOfWork unitOfWork;
      
        private ISharedIdentityService sharedIdentityService;
  

        public GenericService(IUnitOfWork unitOfWork, IGenericRepository<TEntity, TIdentification> genericRepository, ISharedIdentityService sharedIdentityService, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _genericRepository = genericRepository;
            _sharedIdentityService = sharedIdentityService;
            _logger = logger;
        }

        public GenericService(IUnitOfWork unitOfWork, ISharedIdentityService sharedIdentityService)
        {
            this.unitOfWork = unitOfWork;
          
            this.sharedIdentityService = sharedIdentityService;
          
        }

        public virtual async Task<Response<TDto>> AddAsync<TAdd>(TAdd dto) where TAdd : IDTO, new()
        {
            try
            {
                var newEntity = ObjectMapper.Mapper.Map<TEntity>(dto);
                await _genericRepository.AddAsync(newEntity);
                await _unitOfWork.CommitAsync();
                var newDto = ObjectMapper.Mapper.Map<TDto>(newEntity);

                _logger.LogInformation("Kayıt ekleme başarı ile tamamlandı.");

                return Response<TDto>.Success(newDto, 200);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public virtual async Task<Response<IEnumerable<TDto>>> GetAllAsync()
        {
            List<TDto> dtos = ObjectMapper.Mapper.Map<List<TDto>>(await _genericRepository.GetAll(predicate: x => x.IsDeleted == false));
            return Response<IEnumerable<TDto>>.Success(dtos, 200);
        }

        public virtual async Task<Response<TDto>> GetByIdAsync(TIdentification id)
        {
            TEntity entity = await _genericRepository.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted) return Response<TDto>.Fail("Kayıt bulunamadı!", 404, true);

            return Response<TDto>.Success(ObjectMapper.Mapper.Map<TDto>(entity), 200);
        }

        public virtual async Task<Response<NoDataDto>> RemoveAsync(TIdentification id)
        {
            TEntity entity = await _genericRepository.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted) return Response<NoDataDto>.Fail("Kayıt bulunamadı!", 404, true);

            _genericRepository.Remove(entity);
            await _unitOfWork.CommitAsync();

            return Response<NoDataDto>.Success(204);
        }

        //public virtual async Task<Response<NoDataDto>> UpdateAsync(TDto dto, int id)
        //{
        //    var isExistEntity = await _genericRepository.GetByIdAsync(id);

        //    if(isExistEntity == null)
        //    {
        //        return Response<NoDataDto>.Fail("Id not found", 404, true);
        //    }

        //    var updatedEntity = ObjectMapper.Mapper.Map<TEntity>(dto);
        //    var userId = _sharedIdentityService.GetUserId;
        //    updatedEntity.ModifiedBy = userId;
        //    updatedEntity.ModifiedDate = DateTime.Now;
        //    _genericRepository.Update(updatedEntity);
        //    await _unitOfWork.CommitAsync();

        //    return Response<NoDataDto>.Success(204);
        //}

        public virtual async Task<Response<NoDataDto>> UpdateAsync<TUpdate>(TUpdate dto, TIdentification id)
            where TUpdate : IDTO, new()
        {
            TEntity entity = await _genericRepository.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted) return Response<NoDataDto>.Fail("Kayıt bulunamadı!", 404, true);

            entity = ObjectMapper.Mapper.Map(dto, entity);

            _genericRepository.Update(entity);
            await _unitOfWork.CommitAsync();

            return Response<NoDataDto>.Success(204);
        }

        public virtual async Task<Response<IEnumerable<TDto>>> Where(Expression<Func<TEntity, bool>> predicate)
        {
            var list = _genericRepository.Where(predicate);

            var listDto = ObjectMapper.Mapper.Map<IEnumerable<TDto>>(await list.ToListAsync());

            return Response<IEnumerable<TDto>>.Success(listDto, 200);
        }
    }
}
