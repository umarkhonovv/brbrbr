using System.Text.RegularExpressions;
using AutoMapper;
using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.CommandHandlers;

public partial class CreateBinLocationCellsCommandHandler(
    IBinLocationCellsService binLocationCellsService,
    IBinLocationsService binLocationsService,
    IMapper mapper) : ICommandHandler<CreateBinLocationCellCommand, BinLocationCell>
{
    public async Task<BinLocationCell> Handle(CreateBinLocationCellCommand request, CancellationToken cancellationToken)
    {
        var binLocation = await binLocationsService.GetByIdAsync(request.BinLocationCellCreateDto.BinLocationId, cancellationToken);

        if (binLocation == null)
            throw new ArgumentException($"BinLocation with ID {request.BinLocationCellCreateDto.BinLocationId} does not exist.");

        var binLocationCell = mapper.Map<BinLocationCell>(request.BinLocationCellCreateDto);
        
        binLocationCell.Code = await GenerateNextCodeAsync();
        
        var result = await binLocationCellsService.CreateAsync(binLocationCell, cancellationToken);
        
        if (result == null)
            throw new InvalidOperationException("Failed to create BinLocationCell.");

        return result;
    }
    
    
    
    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await binLocationCellsService.Get()
            .OrderByDescending(c => c!.Code)
            .Select(c => c!.Code)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
            nextNumber = int.Parse(lastCard.Substring(4)) + 1;
        
        return $"BLC-{nextNumber:D4}";
    }

    [GeneratedRegex(@"^BLC-\d{4}$")]
    private static partial Regex MyRegex();
}