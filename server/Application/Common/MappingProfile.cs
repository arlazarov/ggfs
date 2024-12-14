using AutoMapper;
using Domain.Entities;
using Shared.Dtos.Users;

namespace Application.Common;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserDto, User>().ForMember(dest => dest.HashedPassword,
                                             opt => opt.Ignore());
    }
}
