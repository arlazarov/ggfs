using Shared.Dtos.Users;

namespace Application.Common;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateUserDto, User>(MemberList.Source)
            .ForMember(dest => dest.HashedPassword, opt => opt.Ignore())
            .ForSourceMember(src => src.Password, opt => opt.DoNotValidate());

        CreateMap<UpdateUserDto, User>(MemberList.Source)
            .ForMember(dest => dest.HashedPassword, opt => opt.Ignore())
            .ForSourceMember(src => src.Password, opt => opt.DoNotValidate());
    }
}
