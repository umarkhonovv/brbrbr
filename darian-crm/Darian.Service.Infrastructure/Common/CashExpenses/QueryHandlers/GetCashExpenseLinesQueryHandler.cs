using AutoMapper;
using Darian.Service.Application.Common.CashExpenses.Queries;
using Darian.Service.Application.Common.CashExpenses.Services;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashExpenses.QueryHandlers;

internal class GetCashExpenseLinesQueryHandler(
    ICashExpenseService service,
    IMapper mapper
    ) : IQueryHandler<GetCashExpenseLinesQuery, List<CashExpenseLineGetDto>>
{
    public async Task<List<CashExpenseLineGetDto>> Handle(GetCashExpenseLinesQuery request, CancellationToken cancellationToken)
    {
        var query = service.GetLines(asNoTracking: true);

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.CashExpenseId is not null)
            query = query.Where(entity => entity.CashExpenseId == request.Filter.CashExpenseId);

        if (request.Filter.WorkerId is not null)
            query = query.Where(entity => entity.WorkerId == request.Filter.WorkerId);

        query = query
            .Include(entity => entity.CashExpense)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.RequestType)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.RequestStatus)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.Client)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.ServiceEntity)
                    .ThenInclude(entity => entity.ServiceType)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.Branch)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.Worker)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.Item)
                    .ThenInclude(entity => entity.Group)
            .Include(entity => entity.Request)
                .ThenInclude(entity => entity.Item)
                    .ThenInclude(entity => entity.Brand);

        query = query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize);

        var data = await query.ToListAsync(cancellationToken);
        var response = mapper.Map<List<CashExpenseLineGetDto>>(data);

        return response;
    }
}