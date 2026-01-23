using System.Text.RegularExpressions;
using AutoMapper;
using Darian.Service.Application.Common.Services.Commands;
using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Services;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Services.CommandHandlers;

public partial class CreateServiceCommandHandler(
    IServicesService servicesService,
    IMapper mapper,
    IServiceTypesService serviceTypesService,
    IServiceGroupsService serviceGroupsService) : ICommandHandler<CreateServiceCommand, ServiceEntity>
{
    public async Task<ServiceEntity> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var serviceGroup = await serviceGroupsService.GetByIdAsync(request.CreateDto.ServiceGroupId, cancellationToken);

        if (serviceGroup == null)
            throw new ArgumentException($"Service group with ID {request.CreateDto.ServiceGroupId} does not exist.");


        var serviceType = await serviceTypesService.GetByIdAsync(request.CreateDto.ServiceTypeId, cancellationToken);

        if (serviceType == null)
            throw new ArgumentException($"Service type with ID {request.CreateDto.ServiceTypeId} does not exist.");


        var service = mapper.Map<ServiceEntity>(request.CreateDto);
        service.Code = await GenerateNextCodeAsync();
        service.CreatedTime = DateTime.UtcNow.AddHours(5);

        var createdEntity = await servicesService.CreateAsync(service, cancellationToken);
        if (createdEntity == null)
            throw new InvalidOperationException("Failed to create service.");

        return createdEntity;
    }

    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await servicesService.Get(null, new ServicesFilterModel())
            .OrderByDescending(c => c!.Code)
            .Select(c => c!.Code)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
        {
            nextNumber = int.Parse(lastCard.Substring(2)) + 1;
        }

        return $"S-{nextNumber:D4}";
    }

    [GeneratedRegex(@"^S-\d{4}$")]
    private static partial Regex MyRegex();
}