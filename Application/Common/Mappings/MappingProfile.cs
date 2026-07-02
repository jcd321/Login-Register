using AutoMapper;
using LoginRegisterSystem.Domain.Entities;
using LoginRegisterSystem.Application.Users.Dtos;

namespace LoginRegisterSystem.Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
        }
    }
}
