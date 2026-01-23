using Darian.Service.Application.DTOs.Services;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Services.Queries;

public class GetServicesQuery(ServicesFilterModel servicesFilterModel) : IQuery<ServiceGetDto>
{
    public ServicesFilterModel ServicesFilterModel { get; set; } = servicesFilterModel;
}