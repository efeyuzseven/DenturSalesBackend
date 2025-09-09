using AutoMapper;
using D1Tech.Core.DTOs.User;
using D1Tech.Core.Entities.Concretes;
using D1Tech.Dentur.Entities.Concretes;



namespace D1Tech.Dentur.Service
{
    public class DtoMapper : Profile
    {
        public DtoMapper()
        {
            //User
            CreateMap<UserAppDto, UserApp>().ReverseMap();
            CreateMap<UserAppRole, Core.DTOs.User.UserRoleDto>();


        }
    }
}