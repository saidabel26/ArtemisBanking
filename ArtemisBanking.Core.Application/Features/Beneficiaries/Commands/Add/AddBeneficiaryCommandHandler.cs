using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Add
{
    public class AddBeneficiaryCommandHandler : IRequestHandler<AddBeneficiaryCommand>
    {
        private readonly IBeneficiaryRepository _repo;
        private readonly ISavingsAccountRepository _accounts;
        private readonly Core.Application.Interfaces.IIdentityService _identity;
        private readonly IUnitOfWork _uow;
        public AddBeneficiaryCommandHandler(IUnitOfWork uow, IBeneficiaryRepository repo, ISavingsAccountRepository accounts, Core.Application.Interfaces.IIdentityService identity)
        { _uow = uow; _repo = repo; _accounts = accounts; _identity = identity; }
        public async Task Handle(AddBeneficiaryCommand request, CancellationToken cancellationToken)
        {
            var dest = await _accounts.GetByNumberAsync(request.AccountNumberDestino) ?? throw new InvalidOperationException("Cuenta destino no encontrada");
            OperationRules.Active(dest);
            if (dest.UserId == request.OwnerUserId) throw new InvalidOperationException("Elige una cuenta de otro titular.");
            var existing = await _repo.GetByOwnerAndAccountAsync(request.OwnerUserId, request.AccountNumberDestino);
            if (existing != null) throw new InvalidOperationException("El beneficiario ya está registrado.");
            var owner = await _identity.GetByIdAsync(dest.UserId);
            var first = owner?.FirstName ?? string.Empty;
            var last = owner?.LastName ?? string.Empty;
            await _repo.AddAsync(new Beneficiary
            {
                OwnerUserId = request.OwnerUserId,
                AccountNumberDestino = request.AccountNumberDestino,
                NombreBeneficiarioCache = first,
                ApellidoBeneficiarioCache = last
            });
            await _uow.SaveChangesAsync();
        }
    }
}
