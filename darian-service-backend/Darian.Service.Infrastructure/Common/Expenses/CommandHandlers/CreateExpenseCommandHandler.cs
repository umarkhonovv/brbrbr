using AutoMapper;
using Darian.Service.Application.Common.Assets;
using Darian.Service.Application.Common.Cars.Service;
using Darian.Service.Application.Common.Expenses.Commands;
using Darian.Service.Application.Common.Expenses.Service;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Expenses;
using Darian.Service.Persistence.DataContexts;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Expenses.CommandHandlers
{
    public class CreateExpenseCommandHandler(
        IExpenseService expenseService,
        ICarsService carsService,
        ApplicationDbContext dbContext,
        IHttpContextAccessor httpContextAccessor,
        IMapper mapper) : ICommandHandler<CreateExpenseCommand, Expense>
    {
        public async Task<Expense> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            var dto = request.ExpenseCreateDto;

            var user = httpContextAccessor.HttpContext?.User;

            var workerIdClaim = user?.Claims.FirstOrDefault(c => c.Type == "WorkerId")?.Value;
            int currentWorkerId = string.IsNullOrEmpty(workerIdClaim) ? 0 : int.Parse(workerIdClaim);

            var car = await carsService.Get(c => c.Id == dto.CarId).FirstOrDefaultAsync(cancellationToken);

            if (car is null)
                throw new ArgumentException($"Vehicle with ID {dto.CarId} not found.");

            if (currentWorkerId != -1)
            {
                if (car.WorkerId == null || car.WorkerId != currentWorkerId)
                {
                    throw new UnauthorizedAccessException("This vehicle is not assigned to you.");
                }
            }

            if (dto.Odometer < car.OdometerCurrent)
                throw new InvalidOperationException($"Odometer error. Current: {car.OdometerCurrent}");

            var expense = mapper.Map<Expense>(dto);

            var lastId = await expenseService.Get(null).Select(e => (long?)e.Id).MaxAsync(cancellationToken) ?? 0;
            expense.Id = (int)(lastId + 1);
            expense.CreatedTime = DateTime.UtcNow.AddHours(5);

            car.OdometerCurrent = dto.Odometer;
            await carsService.UpdateAsync(car, cancellationToken);

            var result = await expenseService.CreateAsync(expense, cancellationToken);

            if (dto.Assets != null && dto.Assets.Any())
            {
                var assetKeys = dto.Assets.Select(a => a.Key).ToList();

                var assets = await dbContext.Assets
                    .Where(a => assetKeys.Contains(a.Key))
                    .ToListAsync(cancellationToken);

                foreach (var asset in assets)
                    asset.ExpenseId = result.Id;

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
    }
}
