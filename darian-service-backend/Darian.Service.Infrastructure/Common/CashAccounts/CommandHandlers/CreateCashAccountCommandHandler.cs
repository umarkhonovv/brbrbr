using AutoMapper;
using Darian.Service.Application.Common.CashAccounts.Commands;
using Darian.Service.Application.Common.CashAccounts.Services;
using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.CashAccounts;

namespace Darian.Service.Infrastructure.Common.CashAccounts.CommandHandlers;

internal class CreateCashAccountCommandHandler(
    IMapper mapper,
    ICashAccountService service
    ) : ICommandHandler<CreateCashAccountCommand, CashAccountGetDto>
{
    public async Task<CashAccountGetDto> Handle(CreateCashAccountCommand request, CancellationToken cancellationToken)
    {
        var account = mapper.Map<CashAccount>(request.Dto);
        await service.CreateAsync(account);

        return mapper.Map<CashAccountGetDto>(account);
    }
}