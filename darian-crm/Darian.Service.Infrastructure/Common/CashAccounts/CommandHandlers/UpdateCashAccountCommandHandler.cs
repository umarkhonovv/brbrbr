using AutoMapper;
using Darian.Service.Application.Common.CashAccounts.Commands;
using Darian.Service.Application.Common.CashAccounts.Services;
using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;

namespace Darian.Service.Infrastructure.Common.CashAccounts.CommandHandlers;

internal class UpdateCashAccountCommandHandler(
    IMapper mapper,
    ICashAccountService service,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateCashAccountCommand, CashAccountUpdateDto>
{
    public async Task<CashAccountUpdateDto> Handle(UpdateCashAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await service.GetByIdAsync(request.Dto.Id)
            ?? throw new ArgumentException($"Cash account is not exist with ID '{request.Dto.Id}'");
        
        account.AccountName = request.Dto.AccountName;
        account.Balance = request.Dto.Balance;

        await dbContext.SaveChangesAsync(cancellationToken);

        return request.Dto;
    }
}