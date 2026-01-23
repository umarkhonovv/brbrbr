using Darian.Service.Application.Common.Cars.Commands;
using Darian.Service.Application.Common.Cars.Service;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Cars.CommandHandlers
{
    public class UpdateCarCommandHandler(
    ApplicationDbContext dbContext,
    IWorkersService workersService) : ICommandHandler<UpdateCarCommand, bool>
    {
        public async Task<bool> Handle(UpdateCarCommand request, CancellationToken cancellationToken)
        {
            var carUpdateDto = request.CarUpdateDto;

            var worker = await workersService.GetByIdAsync(carUpdateDto.WorkerId, cancellationToken);
            if (worker is null)
                throw new ArgumentException($"Worker with ID {carUpdateDto.WorkerId} does not exist.");

            var car = await dbContext.Cars
                .FirstOrDefaultAsync(c => c.Id == carUpdateDto.Id, cancellationToken);

            if (car is null)
                throw new ArgumentException($"Vehicle with ID {carUpdateDto.Id} does not exist.");

            car.Model = carUpdateDto.Model;
            car.Number = carUpdateDto.Number;
            car.WorkerId = carUpdateDto.WorkerId;
            car.Region = carUpdateDto.Region;
            car.Attorney = carUpdateDto.Attorney;
            car.OdometerCurrent = carUpdateDto.OdometerCurrent;

            car.ModifiedTime = DateTime.UtcNow.AddHours(5);

            var result = await dbContext.SaveChangesAsync(cancellationToken);

            if (result <= 0)
                throw new InvalidOperationException("Failed to update vehicle record in database.");

            return true;
        }
    }
}

