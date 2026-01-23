using Darian.Service.Application.Common.Expenses.Queries;
using Darian.Service.Application.Common.Expenses.Service;
using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Domain.Common.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Expenses.QueryHandlers
{
    public class GetExpensesQueryHandler(
        IExpenseService expenseService,
        IHttpContextAccessor httpContextAccessor) : IQueryHandler<GetExpensesQuery, ExpenseGetDto>
    {
        public async Task<ExpenseGetDto> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
        {
            var filter = request.FilterModel; 
            var query = expenseService.Get(null);

            var user = httpContextAccessor.HttpContext?.User;
            var workerIdStr = user?.Claims.FirstOrDefault(c => c.Type == "WorkerId")?.Value;
            int currentWorkerId = string.IsNullOrEmpty(workerIdStr) ? 0 : int.Parse(workerIdStr);

            if (currentWorkerId != -1)
            {
                query = query.Where(e => e.Car.WorkerId == currentWorkerId);
            }


            if (filter.Id.HasValue && filter.Id > 0)
                query = query.Where(e => e.Id == filter.Id);

            if (filter.CarId.HasValue && filter.CarId > 0)
                query = query.Where(e => e.CarId == filter.CarId);

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var keyword = filter.Keyword.ToLower();
                query = query.Where(e => e.Comment.ToLower().Contains(keyword) ||
                                         e.Car.Number.ToLower().Contains(keyword));
            }

            if (filter.FromAmount.HasValue)
                query = query.Where(e => e.Amount >= filter.FromAmount);
            if (filter.ToAmount.HasValue)
                query = query.Where(e => e.Amount <= filter.ToAmount);

            if (filter.FromOdometer.HasValue)
                query = query.Where(e => e.Odometer >= filter.FromOdometer);
            if (filter.ToOdometer.HasValue)
                query = query.Where(e => e.Odometer <= filter.ToOdometer);

           
            var count = await query.CountAsync(cancellationToken);

            var expenses = await query
                .OrderByDescending(e => e.Id)
                .Skip(filter.PageSize * filter.Skip)
                .Take(filter.PageSize)
                .Select(e => new ExpensesGetLines
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    Odometer = e.Odometer,
                    Comment = e.Comment,
                    CarId = e.CarId,
                    CarNumber = e.Car.Number,
                    CreatedTime = e.CreatedTime.DateTime,
                    Assets = e.Assets.Select(a => new ExpenseAssetGetDto
                    {
                        Id = a.Id,
                        Key = a.Key
                    }).ToList()
                })
        .ToListAsync(cancellationToken);


            return new ExpenseGetDto
            {
                Count = count,
                Expenses = expenses
            };
        }
    }
}
