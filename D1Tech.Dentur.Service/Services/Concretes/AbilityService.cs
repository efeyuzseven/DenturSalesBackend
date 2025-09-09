using D1_Tech.Core.Utilities.PagesList;
using D1Tech.Dentur.Data.Repositories.Abstracts;
using D1Tech.Dentur.Data.Repositories.Concretes;
using D1Tech.Dentur.Entities.Concretes;
using D1Tech.Dentur.Entities.DTOs.Ability;
using D1Tech.Dentur.Service.Extensions;
using D1Tech.Dentur.Service.Services.Abstracts;
using D1Tech.Dentur.Service.Utilities;
using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Dentur.Shared.Exceptions;
using D1Tech.Dentur.Shared.Services;
using D1Tech.Core.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace D1Tech.Dentur.Service.Services.Concretes
{
    public class AbilityService : GenericService<Ability, AbilityDto, int>, IAbilityService
    {
        private readonly IAbilityRepository _abilityRepository;
      
        public AbilityService(IUnitOfWork unitOfWork, IAbilityRepository abilityRepository, ISharedIdentityService sharedIdentityService, ILogger<IAbilityService> logger) : base(unitOfWork, abilityRepository, sharedIdentityService, logger)
        {
            _abilityRepository = abilityRepository;
           
        }

        public async Task<Response<IPagedList<AbilityDto>>> GetAllPagedAsync(AbilitySearchDto abilitySearchDto, int pageNumber, int pageSize)
        {
            var result = await _genericRepository.GetAllPagedSelectAsync(
                selector: x => ObjectMapper.Mapper.Map<AbilityDto>(x),
                predicate: PredicateHelper<Ability, AbilitySearchDto>.Predicate(abilitySearchDto)
                        .AddExpression(x => x.IsDeleted == false),
                pageNumber: pageNumber, pageSize: pageSize);

            return Response<IPagedList<AbilityDto>>.Success(result, 200);
        }

        public override async Task<Response<AbilityDto>> GetByIdAsync(int id)
        {
            var ability = await _genericRepository.GetFirst(
                    predicate: x => x.Id == id && x.IsDeleted == false) ?? throw new NotFoundException();
            var result = ObjectMapper.Mapper.Map<AbilityDto>(ability);

            return Response<AbilityDto>.Success(result, 200);
        }

        public async Task<Response<AbilityDto>> AddAsync(CreateAbilityDto abilityDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                Ability ability;
                ability = await _abilityRepository.GetByNameAsync(abilityDto.Name);
                if (ability != null)
                {
                    ability.IsDeleted = false;
                    ability.Description = abilityDto.Description;
                    _abilityRepository.Update(ability);
                    await _unitOfWork.CommitAsync();
                }
                else
                {
                    ability = ObjectMapper.Mapper.Map<Ability>(abilityDto);
                    await _genericRepository.AddAsync(ability);
                    await _unitOfWork.CommitAsync();
                }
                var resultDto = ObjectMapper.Mapper.Map<AbilityDto>(ability);
                await _unitOfWork.CommitTransactionAsync();
                return Response<AbilityDto>.Success(resultDto, 201);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<Response<AbilityDto>> UpdateAsync(int id, UpdateAbilityDto abilityDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var existingAbility = await _genericRepository.GetByIdAsync(id);
                if (existingAbility == null || existingAbility.IsDeleted)
                    throw new NotFoundException($"Ability with id {id} not found");

                ObjectMapper.Mapper.Map(abilityDto, existingAbility);
                _genericRepository.Update(existingAbility);
                await _unitOfWork.CommitAsync();
                var resultDto = ObjectMapper.Mapper.Map<AbilityDto>(existingAbility);
                await _unitOfWork.CommitTransactionAsync();
                return Response<AbilityDto>.Success(resultDto, 200);
            }
            catch (Exception)
            {
                await _unitOfWork?.RollbackAsync();
                throw;
            }
        }

        public override async Task<Response<NoDataDto>> RemoveAsync(int id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var ability = await _genericRepository.GetByIdAsync(id);
                if (ability == null || ability.IsDeleted)
                    throw new NotFoundException($"Ability with id {id} not found");

                ability.IsDeleted = true;
                _genericRepository.Update(ability);
                await _unitOfWork.CommitAsync();
                await _unitOfWork.CommitTransactionAsync();
                return Response<NoDataDto>.Success(204);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        //public async Task AddAbilityToStaffAsync(string staffId, string abilityName)
        //{
        //    await _unitOfWork.BeginTransactionAsync();

        //    try
        //    {
        //        var staff = await _staffRepository.GetByIdAsync(staffId);
        //        var ability = await _abilityRepository.GetByNameAsync(abilityName);

        //        if (staff == null || ability == null)
        //        {
        //            throw new Exception("Staff or Ability not found");
        //        }

        //        staff.StaffAbilities.Add(new StaffAbility
        //        {
        //            StaffId = staffId,
        //            AbilityId = ability.Id
        //        });

        //        await _staffAbilityRepository.AddStaffAbilityAsync(staffId, ability.Id);

        //        await _staffRepository.UpdateAsync(staff);
        //        await _unitOfWork.CommitTransactionAsync();
        //    }
        //    catch
        //    {
        //        await _unitOfWork.RollbackAsync();
        //        throw;
        //    }
        //}

        public async Task AddAbilityToStaffAsync(string staffId, string abilityName)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var ability = await _abilityRepository.GetByNameAsync(abilityName);

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task RemoveAbilityFromStaffAsync(string staffId, string abilityName)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var ability = await _abilityRepository.GetByNameAsync(abilityName);


                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
