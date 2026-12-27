using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Mappings.EntitiesAndDtos
{
    public class CommerceProfile : Profile
    {
        public CommerceProfile()
        {
            CreateMap<Commerce, CommerceDto>()
                .ForCtorParam("Id", opt => opt.MapFrom(s => s.Id.ToString()));
        }
    }
}
