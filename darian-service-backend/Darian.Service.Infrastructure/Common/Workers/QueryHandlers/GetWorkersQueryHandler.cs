using Darian.Service.Application.Common.Workers.Queries;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Workers.QueryHandlers;

public class GetWorkersQueryHandler(IWorkersService workersService) : IQueryHandler<GetWorkersQuery, WorkerGetDto>
{
    public async Task<WorkerGetDto> Handle(GetWorkersQuery request, CancellationToken cancellationToken)
    {
        var query = workersService.Get(null);

        var count = query.Count();

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Keyword))
        {
            var keyword = request.FilterModel.Keyword;
            query = query.Where(c =>
                c.Name.ToLower().Contains(keyword.ToLower()) ||
                c.PhoneNumber.ToLower().Contains(keyword.ToLower()));
        }

        if (request.FilterModel.GroupId != 0)
            query = query.Where(c => c.GroupId == request.FilterModel.GroupId);

        if (request.FilterModel.BranchId != 0)
            query = query.Where(c => c.BranchId == request.FilterModel.BranchId);

        if (request.FilterModel.Id is not null)
            query = query.Where(entity => entity.Id == request.FilterModel.Id);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Name))
            query = query.Where(c => c.Name.ToLower().Contains(request.FilterModel.Name.ToLower()));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.PhoneNumber))
            query = query.Where(c => c.PhoneNumber.ToLower().Contains(request.FilterModel.PhoneNumber.ToLower()));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Region))
            query = query.Where(c => c.Region.Equals(request.FilterModel.Region));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Status))
            query = query.Where(c => c.Status == request.FilterModel.Status);


        query = query
            .OrderByDescending(c => c.Code)
            .Skip(request.FilterModel.PageSize * request.FilterModel.Skip)
            .Take(request.FilterModel.PageSize);


        var workers = await query.Select(worker => new WorkersGetLines
        {
            Id = worker!.Id,
            Code = worker.Code,
            Name = worker.Name,
            PhoneNumber = worker.PhoneNumber,
            BranchId = worker.Branch.Id,
            BranchName = worker.Branch.Name,
            GroupId = worker.GroupId,
            GroupName = worker.Group.Name,
            Region = worker.Region,
            Status = worker.Status,
            CashAccountId = worker.CashAccountId,
            CashAccountBalance = worker.CashAccount.Balance,
            CashAccountName = worker.CashAccount.AccountName,
        }).ToListAsync(cancellationToken);

        return new WorkerGetDto
        {
            Count = count,
            Workers = workers
        };
    }
}