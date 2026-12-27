using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Mappings.EntitiesAndDtos
{
    public class CreditCardConsumptionProfile : Profile
    {
        public CreditCardConsumptionProfile()
        {
            CreateMap<CreditCardConsumption, CreditCardConsumptionDto>();
        }
    }
}
