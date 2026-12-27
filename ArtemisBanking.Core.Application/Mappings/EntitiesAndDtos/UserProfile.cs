using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities; // placeholder if we later have domain user aggregate

namespace ArtemisBanking.Core.Application.Mappings.EntitiesAndDtos
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // Mapping removed due to circular dependency. Will be handled in Identity layer.
            // CreateMap<AppUser, UserResponseDto>();
        }
    }
}
