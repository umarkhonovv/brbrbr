using AutoMapper;
using Darian.Service.Application.Common.Services.Commands;
using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Application.DTOs.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Services.CommandHandlers;

public class UpdateServiceCommandHandler(
    IServicesService servicesService,
    IServiceTypesService serviceTypesService,
    IServiceGroupsService serviceGroupsService,
    IMapper mapper,
    IUserContext userContext,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateServiceCommand, ServiceUpdateDto>
{
    public async Task<ServiceUpdateDto> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await servicesService.GetByIdAsync(request.ServiceUpdateDto.Id, cancellationToken);

        if (service == null)
            throw new ArgumentException($"Service with ID {request.ServiceUpdateDto.Id} does not exist.");

        var serviceType = await serviceTypesService.GetByIdAsync(request.ServiceUpdateDto.ServiceTypeId, cancellationToken);

        if (serviceType == null)
            throw new ArgumentException($"ServiceType with ID {request.ServiceUpdateDto.ServiceTypeId} does not exist.");

        var serviceGroup = await serviceGroupsService.GetByIdAsync(request.ServiceUpdateDto.ServiceGroupId, cancellationToken);

        if (serviceGroup == null)
            throw new ArgumentException($"ServiceGroup with ID {request.ServiceUpdateDto.ServiceGroupId} does not exist.");

        var log = new AuditLog
        {
            EntityId = service.Id,
            EntityType = nameof(ServiceEntity),
            ModifiedById = userContext.GetRequiredUserId(),
            ModifiedTime = DateTimeOffset.UtcNow,
            OldValueJson = await GetChangesAsync(service.Id, cancellationToken)
        };

        service.ModifiedTime = DateTime.UtcNow.AddHours(5);
        service.Name = request.ServiceUpdateDto.Name;
        service.ServiceTypeId = request.ServiceUpdateDto.ServiceTypeId;
        service.ServiceGroupId = request.ServiceUpdateDto.ServiceGroupId;
        service.Price = request.ServiceUpdateDto.Price;


        var result = await servicesService.UpdateAsync(service, cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to update service.");

        log.NewValueJson = await GetChangesAsync(service.Id);
        await dbContext.AddAsync(log);
        await dbContext.SaveChangesAsync();

        return mapper.Map<ServiceUpdateDto>(result);
    }

    private async Task<string> GetChangesAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext
            .Set<ServiceEntity>()
            .AsNoTracking()
            .Select(service => new ServiceGetLines()
            {
                Id = service!.Id,
                Code = service.Code,
                Name = service.Name,
                ServiceTypeId = service.ServiceTypeId,
                ServiceGroupId = service.ServiceGroupId,
                ServiceTypeName = service.ServiceType.Name,
                ServiceGroupName = service.ServiceGroup.Name
            })
            .FirstOrDefaultAsync(entity => entity.Id == id);

        var option = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
        };

        return JsonSerializer.Serialize(entity, option);
    }
}