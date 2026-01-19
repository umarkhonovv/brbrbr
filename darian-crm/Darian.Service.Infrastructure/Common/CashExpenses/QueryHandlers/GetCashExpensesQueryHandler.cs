using AutoMapper;
using Darian.Service.Application.Common.CashExpenses.Queries;
using Darian.Service.Application.Common.CashExpenses.Services;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashExpenses.QueryHandlers;

internal class GetCashExpensesQueryHandler(
    ICashExpenseService service,
    IMapper mapper
    ) : IQueryHandler<GetCashExpensesQuery, List<CashExpenseGetDto>>
{
    public async Task<List<CashExpenseGetDto>> Handle(GetCashExpensesQuery request, CancellationToken cancellationToken)
    {
        var query = service.GetExpenses(asNoTracking: true);

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.CashAccountId is not null)
            query = query.Where(entity => entity.CashAccountId == request.Filter.CashAccountId);

        if (request.Filter.IsCompleted is not null)
            query = request.Filter.IsCompleted.Value
                ? query.Include(entity => entity.Lines.Where(line => line.Request.RequestStatusId > 5))
                : query.Include(entity => entity.Lines.Where(line => line.Request.RequestStatusId <= 5));

        query = query
            .Include(entity => entity.CashAccount)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.CreateByUser)
                    .ThenInclude(entity => entity.Role)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.RequestType)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.RequestStatus)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.Client)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.ServiceEntity)
                        .ThenInclude(entity => entity.ServiceType)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.Branch)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.Worker)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.Item)
                        .ThenInclude(entity => entity.Group)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Request)
                    .ThenInclude(entity => entity.Item)
                        .ThenInclude(entity => entity.Brand);

        query = query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize);

        var data = await query.ToListAsync();

        //var data = await query.Select(entity => new CashExpenseGetDto()
        //{
        //    Id = entity.Id,
        //    CashAccountId = entity.CashAccountId,
        //    Amount = entity.Amount,
        //    CashAccountName = entity.CashAccount.AccountName,
        //    Lines = entity.Lines.OrderByDescending(l => l.Id)
        //        .Select(line => new CashExpenseLineGetDto
        //        {
        //            Id = line.Id,
        //            Amount = line.Amount,
        //            PostDate = line.PostDate,
        //            CashExpenseId = line.CashExpenseId,
        //            RequestId = line.RequestId,
        //        }).ToList()
        //}).ToListAsync(cancellationToken);

        return mapper.Map<List<CashExpenseGetDto>>(data);
    }
}