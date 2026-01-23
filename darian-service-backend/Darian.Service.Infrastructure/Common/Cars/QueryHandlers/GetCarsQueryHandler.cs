using Darian.Service.Application.Common.Cars.Queries;
using Darian.Service.Application.Common.Cars.Service;
using Darian.Service.Application.DTOs.Cars;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Cars.QueryHandlers
{
    public class GetCarsQueryHandler(ICarsService carsService) : IQueryHandler<GetCarsQuery, CarGetDto>
    {
        public async Task<CarGetDto> Handle(GetCarsQuery request, CancellationToken cancellationToken)
        {
            var query = carsService.Get(null);

            if (!string.IsNullOrWhiteSpace(request.FilterModel.Keyword))
            {
                var keyword = request.FilterModel.Keyword.ToLower();
                query = query.Where(c => c.Number.ToLower().Contains(keyword) ||
                                         c.Model.ToLower().Contains(keyword));
            }

            if (request.FilterModel.Id.HasValue && request.FilterModel.Id > 0)
            {
                query = query.Where(entity => entity.Id == request.FilterModel.Id);
            }

            if (request.FilterModel.WorkerId.HasValue && request.FilterModel.WorkerId != 0)
            {
                query = query.Where(c => c.WorkerId == request.FilterModel.WorkerId);
            }



            if (!string.IsNullOrWhiteSpace(request.FilterModel.Model))
                query = query.Where(c => c.Model.ToLower().Contains(request.FilterModel.Model.ToLower()));

            if (!string.IsNullOrWhiteSpace(request.FilterModel.Number))
                query = query.Where(c => c.Number.ToLower().Contains(request.FilterModel.Number.ToLower()));

            if (!string.IsNullOrWhiteSpace(request.FilterModel.Region))
                query = query.Where(c => c.Region.ToLower().Contains(request.FilterModel.Region.ToLower()));

            var count = await query.CountAsync(cancellationToken);

            int pageSize = request.FilterModel.PageSize > 0 ? request.FilterModel.PageSize : 10;

            int skipCount = request.FilterModel.Skip >= 0 ? request.FilterModel.Skip : 0;

            var cars = await query
                .OrderByDescending(c => c.Id)
                .Skip(skipCount * pageSize) 
                .Take(pageSize)    
                .Select(car => new CarsGetLines
                {
                    Id = car.Id,
                    Number = car.Number,
                    Model = car.Model,
                    Region = car.Region,
                    WorkerId = car.WorkerId,
                    WorkerName = car.Worker != null ? car.Worker.Name : default,
                    OdometerCurrent = car.OdometerCurrent,
                    Attorney = car.Attorney,
                    CreatedTime = car.CreatedTime.DateTime
                })
                .ToListAsync(cancellationToken);

            return new CarGetDto
            {
                Count = count,
                Cars = cars
            };
        }
    }
}