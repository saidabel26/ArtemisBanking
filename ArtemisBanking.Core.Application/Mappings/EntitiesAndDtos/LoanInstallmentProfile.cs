using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Mappings.EntitiesAndDtos
{
    public class LoanInstallmentProfile : Profile
    {
        public LoanInstallmentProfile()
        {
            CreateMap<LoanInstallment, LoanInstallmentDto>()
                .ForCtorParam("Number", opt => opt.MapFrom(s => s.NumeroCuota))
                .ForCtorParam("ScheduledDate", opt => opt.MapFrom(s => s.FechaPagoProgramada))
                .ForCtorParam("AmountDue", opt => opt.MapFrom(s => s.ValorCuota))
                .ForCtorParam("Paid", opt => opt.MapFrom(s => s.Pagada))
                .ForCtorParam("Late", opt => opt.MapFrom(s => s.Atrasada))
                .ForCtorParam("PaidDate", opt => opt.MapFrom(s => s.FechaPagoReal))
                .ForCtorParam("PaidAccumulated", opt => opt.MapFrom(s => s.MontoPagadoAcumulado));
        }
    }
}
