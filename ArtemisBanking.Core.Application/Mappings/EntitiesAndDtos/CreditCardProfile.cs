using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Mappings.EntitiesAndDtos
{
    public class CreditCardProfile : Profile
    {
        public CreditCardProfile()
        {
            CreateMap<CreditCard, CreditCardResponseDto>()
                .ForCtorParam("Id", opt => opt.MapFrom(s => s.Id.ToString()))
                .ForCtorParam("Number", opt => opt.MapFrom(s => s.Numero))
                .ForCtorParam("Limit", opt => opt.MapFrom(s => s.Limite))
                .ForCtorParam("Debt", opt => opt.MapFrom(s => s.MontoAdeudado))
                .ForCtorParam("Expiration", opt => opt.MapFrom(s => s.FechaExpiracion))
                .ForCtorParam("Status", opt => opt.MapFrom(s => s.Estado.ToString()))
                .ForCtorParam("ClientId", opt => opt.MapFrom(s => s.ClienteId))
                .ForCtorParam("AdminId", opt => opt.MapFrom(s => s.AdminAsignadorId))
                .ForCtorParam("Consumptions", opt => opt.MapFrom(s => s.Consumos));
        }
    }
}
