using AutoMapper;
using Darian.Service.Application.Common.CashAccounts.Queries;
using Darian.Service.Application.Common.CashAccounts.Services;
using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashAccounts.QueryHandlers;

internal class GetCashAccountsQueryHandler(
    ICashAccountService service,
    IMapper mapper
    ) : IQueryHandler<GetCashAccountsQuery, List<CashAccountGetDto>>
{
    public async Task<List<CashAccountGetDto>> Handle(GetCashAccountsQuery request, CancellationToken cancellationToken)
    {
        var query = service.Get().AsNoTracking();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.AccountName is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.AccountName, $"%{request.Filter.AccountName}%"));

        query = query
            .OrderByDescending(entity => entity.Id)
            .Include(entity => entity.CashExpense)
            .Include(entity => entity.Workers)
                .ThenInclude(entity => entity.Group)
            .Include(entity => entity.Workers)
                .ThenInclude(entity => entity.Branch)
            .Include(entity => entity.Users)
                .ThenInclude(entity => entity.Branch)
            .Include(entity => entity.Users)
                .ThenInclude(entity => entity.Role)
            .Include(entity => entity.Users)
                .ThenInclude(entity => entity.Worker)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize);

        var accounts = await query.ToListAsync(cancellationToken);
        var response = mapper.Map<List<CashAccountGetDto>>(accounts);

        return response;
    }
}