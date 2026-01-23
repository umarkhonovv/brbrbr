using AutoMapper;
using Darian.Service.Application.Common.Cars.Commands;
using Darian.Service.Application.Common.Cars.Service;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Cars;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Cars.CommandHandlers
{
    public class CreateCarCommandHandler(
    ICarsService carsService,
    IWorkersService workersService,
    IMapper mapper) : ICommandHandler<CreateCarCommand, Car>
    {
        public async Task<Car> Handle(CreateCarCommand request, CancellationToken cancellationToken)
        {
            var carDto = request.CarCreateDto;

            var isNumberDuplicate = await carsService.Get(c => c.Number == carDto.Number)
                .AnyAsync(cancellationToken);

            if (isNumberDuplicate)
            {
                throw new InvalidOperationException($"Vehicle with license plate '{carDto.Number}' already exists in the system.");
            }

            var worker = await workersService.GetByIdAsync(carDto.WorkerId, cancellationToken);
            if (worker is null)
            {
                throw new ArgumentException($"Worker with ID {carDto.WorkerId} does not exist. A car must be assigned to a valid driver.");
            }

            var car = mapper.Map<Car>(carDto);

            var lastId = await carsService.Get(null)
                .Select(c => (long?)c.Id)
                .MaxAsync(cancellationToken) ?? 0;

            car.Id = (int)(lastId + 1);

            car.CreatedTime = DateTime.UtcNow.AddHours(5);

            var result = await carsService.CreateAsync(car, cancellationToken);

            if (result is null)
            {
                throw new InvalidOperationException("An error occurred while saving the vehicle record to the database.");
            }

            return result;
        }
    }
}
