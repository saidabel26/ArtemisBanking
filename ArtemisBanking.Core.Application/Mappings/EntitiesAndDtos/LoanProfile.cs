using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Mappings.EntitiesAndDtos
{
    public class LoanProfile : Profile
    {
        public LoanProfile()
        {
            CreateMap<Loan, LoanResponseDto>()
                .ForCtorParam("Id", opt => opt.MapFrom(s => s.Id.ToString()))
                .ForCtorParam("Number", opt => opt.MapFrom(s => s.Numero))
                .ForCtorParam("Capital", opt => opt.MapFrom(s => s.MontoCapital))
                .ForCtorParam("AnnualInterest", opt => opt.MapFrom(s => s.InteresAnual))
                .ForCtorParam("TermMonths", opt => opt.MapFrom(s => s.PlazoMeses))
                .ForCtorParam("Status", opt => opt.MapFrom(s => s.Estado.ToString()))
                .ForCtorParam("ClientId", opt => opt.MapFrom(s => s.ClienteId))
                .ForCtorParam("AdminId", opt => opt.MapFrom(s => s.AdminAsignadorId))
                .ForCtorParam("Installments", opt => opt.MapFrom(s => s.Cuotas));
        }
    }
}
