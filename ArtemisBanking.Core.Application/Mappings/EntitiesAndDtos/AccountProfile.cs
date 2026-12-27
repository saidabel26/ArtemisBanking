using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Mappings.EntitiesAndDtos
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<SavingsAccount, SavingsAccountDto>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id.ToString()))
                .ForMember(d => d.Number, opt => opt.MapFrom(s => s.NumeroCuenta))
                .ForMember(d => d.AccountType, opt => opt.MapFrom(s => s.TipoCuenta.ToString()))
                .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Estado.ToString()));
        }
    }
}
