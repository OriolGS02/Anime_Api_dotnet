using AutoMapper;
using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Helper
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Anime, AnimeDto>();
            CreateMap<AnimeDto, Anime>();
            CreateMap<AnimationStudio, AnimationStudiosDto>();
            CreateMap<AnimationStudiosDto, AnimationStudio>();
            CreateMap<Review, ReviewDto>();
            CreateMap<ReviewDto, Review>();
            CreateMap<Reviewer, ReviewerDto>();
            CreateMap<ReviewerDto, Reviewer>();
            CreateMap<Anime, AnimeDetailDto>();
            CreateMap<Review, ReviewDetailsDto>();
            //CreateMap<User, UserCreationDto>();
            CreateMap<UserCreationDto, User>();
        }
    }
}
