using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CreateSecondary
{
    public class CreateSecondaryAccountCommandHandler : IRequestHandler<CreateSecondaryAccountCommand, SavingsAccountDto>
    {
        private readonly IAccountService _accounts;
        private readonly IMapper _mapper;
        private readonly IIdentityService _identity;
        private readonly OperationNotice _notice;
        public CreateSecondaryAccountCommandHandler(OperationNotice notice, IIdentityService identity, IAccountService accounts, IMapper mapper) { _notice = notice; _identity = identity; _accounts = accounts; _mapper = mapper; }
        public async Task<SavingsAccountDto> Handle(CreateSecondaryAccountCommand request, CancellationToken cancellationToken)
        {
            var client = await _identity.GetByIdAsync(request.UserId);
            if (client is null || !client.Active || !client.Roles.Contains("Client"))
                throw new InvalidOperationException("Selecciona un cliente activo.");
            var acc = await _accounts.CreateAccountAsync(request.UserId, principal: false, initialBalance: request.InitialBalance);
            if (request.InitialBalance > 0)
                await _notice.SendAsync(request.UserId, $"Depósito en cuenta [{acc.NumeroCuenta[^4..]}]",
                    $"Se acreditaron RD$ {request.InitialBalance:F2} al abrir la cuenta el {acc.CreatedAt:yyyy-MM-dd HH:mm:ss} UTC.");
            return _mapper.Map<SavingsAccountDto>(acc);
        }
    }
}
