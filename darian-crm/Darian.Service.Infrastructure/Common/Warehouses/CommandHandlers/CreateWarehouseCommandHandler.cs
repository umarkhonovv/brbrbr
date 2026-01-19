using System.Text.RegularExpressions;
using AutoMapper;
using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.CommandHandlers;

public partial class CreateWarehouseCommandHandler(IWarehousesService warehousesService, IMapper mapper)
    : ICommandHandler<CreateWarehouseCommand, Warehouse>
{
    public async Task<Warehouse> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = mapper.Map<Warehouse>(request.WarehouseCreateDto);
        warehouse.CreatedTime = DateTime.UtcNow.AddHours(5);
        warehouse.Code = await GenerateNextCodeAsync();
        
        var result = await warehousesService.CreateAsync(warehouse, cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to create warehouse.");
        
        return result;
    }

    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await warehousesService.Get()
            .Where(c => true)
            .OrderByDescending(c => c.Code)
            .Select(c => c.Code)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard))
        {
            // Extract numeric part after "WH-"
            if (int.TryParse(lastCard.Substring(3), out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"WH-{nextNumber:D4}";
    }

    [GeneratedRegex(@"^WH-\d{4}$")]
    private static partial Regex MyRegex();
}