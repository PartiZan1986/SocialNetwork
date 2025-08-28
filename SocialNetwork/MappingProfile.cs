using AutoMapper;
using SocialNetwork.Models;
using SocialNetwork.ViewModels;

namespace SocialNetwork
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterViewModel, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ReverseMap();

            CreateMap<User, UserWithFriendExt>();
        }
    }
}