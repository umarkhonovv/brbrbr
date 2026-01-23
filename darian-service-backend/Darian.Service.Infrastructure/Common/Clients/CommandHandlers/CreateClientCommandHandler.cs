using System.Text.RegularExpressions;
using AutoMapper;
using Darian.Service.Application.Common.Clients.Commands;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.Common.Regions.Service;
using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Clients.CommandHandlers;

public partial class CreateClientCommandHandler(
    IClientsService clientsService,
    IClientGroupsService clientGroupsService,
    IRegionsService regionsService,
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateClientCommand, ClientCreateDto>
{
    public async Task<ClientCreateDto> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var group = clientGroupsService.GetByIdAsync(request.ClientCreateDto.GroupId, cancellationToken).Result;
        if (group == null)
            throw new ArgumentException($"Client Group with ID {request.ClientCreateDto.GroupId} does not exist.");
        
        
        var region = await regionsService.GetByIdAsync(request.ClientCreateDto.RegionId, cancellationToken);
        
        if (region == null)
            throw new ArgumentException($"Region with ID {request.ClientCreateDto.RegionId} does not exist.");

        var district = await regionsService.GetDistrictByIdAsync(request.ClientCreateDto.DistrictId, cancellationToken);
        if (district == null || district.RegionId != request.ClientCreateDto.RegionId)
            throw new ArgumentException($"District with ID {request.ClientCreateDto.DistrictId} does not exist or does not belong to the specified region.");


        if (request.ClientCreateDto.VillageId is not null)
        {
            var village = await regionsService.GetVillageByIdAsync(request.ClientCreateDto.VillageId.Value, cancellationToken);
            
            if (village == null || village.DistrictId != request.ClientCreateDto.DistrictId)
                throw new ArgumentException($"Village with ID {request.ClientCreateDto.VillageId} does not exist or does not belong to the specified district.");
        }

        var isUniqueNumber = await dbContext.Clients.AnyAsync(entity => entity.PhoneNumber == request.ClientCreateDto.PhoneNumber, cancellationToken);

        if (isUniqueNumber)
            throw new InvalidOperationException($"Phone number with ${request.ClientCreateDto.PhoneNumber} is already exists.");

        var client = mapper.Map<Client>(request.ClientCreateDto);

        client.Id = await GenerateNextIdCodeAsync();
        client.CreatedTime = DateTimeOffset.UtcNow.AddHours(5);
        client.CardCode = await GenerateNextCardCodeAsync();

        var createdClient = clientsService.CreateAsync(client, cancellationToken).Result;

        if (createdClient == null)
            throw new InvalidOperationException("Failed to create client.");

        return request.ClientCreateDto;
    }

    private async Task<string> GenerateNextCardCodeAsync()
    {
        var lastCard = await clientsService.Get(null, new ClientsFilterModel())
            .OrderByDescending(c => c!.CardCode)
            .Select(c => c!.CardCode)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
            nextNumber = int.Parse(lastCard[2..]) + 1;


        return $"C-{nextNumber:D4}";
    }
    
    private async Task<int> GenerateNextIdCodeAsync()
    {
        var lastCard = await clientsService.Get(null, new ClientsFilterModel())
            .OrderByDescending(c => c!.Id)
            .Select(c => c!.Id)
            .FirstAsync();

        var nextNumber = lastCard + 1;
        return nextNumber;
    }

    [GeneratedRegex(@"^C-\d{4}$")]
    private static partial Regex MyRegex();
}