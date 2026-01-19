using AutoMapper;
using Darian.Service.Application.Common.CashTransactions.Queries;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashAccountTransactions.QueryHandlers;

internal class GetCashAccountTransactionsQueryHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetCashAccountTransactionsQuery, List<CashAccountTransactionGetDto>>
{
    public async Task<List<CashAccountTransactionGetDto>> Handle(GetCashAccountTransactionsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.CashAccountTransactions
            .Include(entity => entity.CashAccount)
            .Include(entity => entity.Lines).ThenInclude(entity => entity.CreatedBy)
            .Include(entity => entity.Lines).ThenInclude(entity => entity.User)
            .AsQueryable();

        if (request.Filter.CashAccountId is not null)
            query = query.Where(entity => entity.CashAccountId == request.Filter.CashAccountId);

        var transactions = await query.ToListAsync(cancellationToken);
        var response = mapper.Map<List<CashAccountTransactionGetDto>>(transactions);

        return response;
    }
}
