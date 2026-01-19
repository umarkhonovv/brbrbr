using Darian.Service.Application.Common.Services.Queries;
using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Application.DTOs.Services;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Services.QueryHandlers;

public class GetServicesQueryHandler(IServicesService servicesService) : IQueryHandler<GetServicesQuery, ServiceGetDto>
{
    public async Task<ServiceGetDto> Handle(GetServicesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.ServicesFilterModel;
        filter.Skip = 0;
        filter.PageSize = int.MaxValue;

        var servicesCount = servicesService.Get(null, filter);
        var services = servicesService.Get(null, request.ServicesFilterModel);

        var serviceLines = await services.Select(service => new ServiceGetLines()
        {
            Id = service!.Id,
            Code = service.Code,
            Name = service.Name,
            ServiceTypeId = service.ServiceTypeId,
            ServiceGroupId = service.ServiceGroupId,
            ServiceTypeName = service.ServiceType.Name,
            ServiceGroupName = service.ServiceGroup.Name,
            Price = service.Price,
            IsCanceled = service.IsCanceled,
        }).ToListAsync(cancellationToken);

        return new ServiceGetDto
        {
            Count = servicesCount.Count(),
            Services = serviceLines
        };
    }
}