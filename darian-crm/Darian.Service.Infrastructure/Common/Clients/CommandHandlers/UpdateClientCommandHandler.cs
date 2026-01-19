using AutoMapper;
using Darian.Service.Application.Common.Clients.Commands;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.Common.Regions.Service;
using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Clients.CommandHandlers;

public class UpdateClientCommandHandler(
    IClientsService clientsService,
    IRegionsService regionsService,
    IClientGroupsService clientGroupsService,
    IUserContext userContext,
    IMapper mapper,
    ApplicationDbContext dbContext) : ICommandHandler<UpdateClientCommand, ClientUpdateDto>
{
    public async Task<ClientUpdateDto> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        
        var group = await clientGroupsService.GetByIdAsync(request.ClientUpdateDto.GroupId, cancellationToken);
        if (group == null)
            throw new ArgumentException($"Client Group with ID {request.ClientUpdateDto.GroupId} does not exist.");

        var client = clientsService.GetByIdAsync(request.ClientUpdateDto.Id, cancellationToken).Result;
        if (client == null)
            throw new ArgumentException($"Client with ID {request.ClientUpdateDto.Id} does not exist.");

        
        var region = await regionsService.GetByIdAsync(request.ClientUpdateDto.RegionId, cancellationToken);
        
        if (region == null)
            throw new ArgumentException($"Region with ID {request.ClientUpdateDto.RegionId} does not exist.");

        var district = await regionsService.GetDistrictByIdAsync(request.ClientUpdateDto.DistrictId, cancellationToken);
        if (district == null || district.RegionId != request.ClientUpdateDto.RegionId)
            throw new ArgumentException($"District with ID {request.ClientUpdateDto.DistrictId} does not exist or does not belong to the specified region.");


        if (request.ClientUpdateDto.VillageId is not null)
        {
            var village = await regionsService.GetVillageByIdAsync(request.ClientUpdateDto.VillageId.Value, cancellationToken);
            
            if (village == null || village.DistrictId != request.ClientUpdateDto.DistrictId)
                throw new ArgumentException($"Village with ID {request.ClientUpdateDto.VillageId} does not exist or does not belong to the specified district.");
        }

        var log = new AuditLog
        {
            EntityId = client.Id,
            EntityType = nameof(Client),
            ModifiedTime = DateTimeOffset.UtcNow,
            ModifiedById = userContext.GetRequiredUserId(),
            OldValueJson = await GetChanges(client.Id, cancellationToken)
        };
        
        client.CardName = request.ClientUpdateDto.CardName;
        client.PhoneNumber = request.ClientUpdateDto.PhoneNumber;
        client.Address = request.ClientUpdateDto.Address;
        client.PhoneNumber1 = request.ClientUpdateDto.PhoneNumber1;
        client.PhoneNumber2 = request.ClientUpdateDto.PhoneNumber2;
        client.PhoneNumber3 = request.ClientUpdateDto.PhoneNumber3;
        client.GroupId = request.ClientUpdateDto.GroupId;
        client.RegionId = request.ClientUpdateDto.RegionId;
        client.DistrictId = request.ClientUpdateDto.DistrictId;
        client.VillageId = request.ClientUpdateDto.VillageId;
        client.TelegramId = request.ClientUpdateDto.TelegramId;
        client.ModifiedTime = DateTime.UtcNow.AddHours(5);
        client.AccountPhone = request.ClientUpdateDto.AccountPhone;

        var updatedClient = clientsService.UpdateAsync(client, cancellationToken).Result;

        log.NewValueJson = await GetChanges(client.Id, cancellationToken);
        await dbContext.AddAsync(log, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (updatedClient == null)
            throw new InvalidOperationException("Failed to update client.");

        return request.ClientUpdateDto;
    }

    private async Task<string> GetChanges(int id, CancellationToken cancellationToken)
    {
        var client = await dbContext.Clients
            .AsNoTracking()
            .Where(entity => entity.Id == id)
            .Include(entity => entity.Region)
            .Include(entity => entity.District)
            .Include(entity => entity.Village)
            .Include(entity => entity.Group)
            .FirstOrDefaultAsync(cancellationToken);

        var clientDto = mapper.Map<ClientGetLines>(client);

        var option = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true,
        };
        var value = JsonSerializer.Serialize(clientDto, option);

        return value;
    }
}