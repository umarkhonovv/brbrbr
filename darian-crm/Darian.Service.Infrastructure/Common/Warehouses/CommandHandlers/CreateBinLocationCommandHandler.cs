using System.Text.RegularExpressions;
using AutoMapper;
using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.CommandHandlers;

public partial class CreateBinLocationCommandHandler(IBinLocationsService binLocationsService, IWarehousesService warehousesService, IMapper mapper)
    : ICommandHandler<CreateBinLocationCommand, BinLocation>
{
    public async Task<BinLocation> Handle(CreateBinLocationCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await warehousesService.GetByIdAsync(request.BinLocationCreateDto.WarehouseId, cancellationToken);

        if (warehouse == null)
            throw new ArgumentException($"Warehouse with ID {request.BinLocationCreateDto.WarehouseId} does not exist.");

        var binLocation = mapper.Map<BinLocation>(request.BinLocationCreateDto);
        binLocation.Code = await GenerateNextCodeAsync();

        var result = await binLocationsService.CreateAsync(binLocation, cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to create bin location.");

        return result;
    }

    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await binLocationsService.Get()
            .Where(c => true)
            .OrderByDescending(c => c.Code)
            .Select(c => c.Code)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard))
        {
            // Extract numeric part after "BL-"
            if (int.TryParse(lastCard.Substring(3), out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"BL-{nextNumber:D4}";
    }

    [GeneratedRegex(@"^BL-\d{4}$")]
    private static partial Regex MyRegex();
}