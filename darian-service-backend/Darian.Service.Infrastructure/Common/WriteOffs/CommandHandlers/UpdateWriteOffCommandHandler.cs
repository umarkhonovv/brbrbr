using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.Common.WriteOffs.Commands;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Writeoffs;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.WriteOffs.CommandHandlers;

public class UpdateWriteOffCommandHandler(IWriteOffsService writeOffsService, IWriteOffStatusesService writeOffStatusesService, IItemWarehousesService itemWarehousesService) : ICommandHandler<UpdateWriteOffCommand, bool>
{
    public async Task<bool> Handle(UpdateWriteOffCommand request, CancellationToken cancellationToken)
    {
        var writeOff = await writeOffsService.GetByIdAsync(request.WriteOffUpdateDto.Id, cancellationToken);
        
        if (writeOff is null)
            throw new ArgumentException($"WriteOff with ID {request.WriteOffUpdateDto.Id} not found.");
        
        var writeOffStatus = await writeOffStatusesService.GetStatuses(x => x.Name == request.WriteOffUpdateDto.WriteOffStatusName).FirstOrDefaultAsync(cancellationToken);
        
        if (writeOffStatus is null)
            throw new ArgumentException($"WriteOffStatus with name {request.WriteOffUpdateDto.WriteOffStatusName} not found.");
        
        
        if (writeOffStatus.Name == "Завершено")
            await UpdateItemWarehouseAsync(writeOff, cancellationToken);
        
        
        writeOff.ModifiedTime = DateTimeOffset.UtcNow.AddHours(5);
        
        writeOff.WriteOffStatusId = writeOffStatus.Id;
        writeOff.AssetKey = request.WriteOffUpdateDto.AssetKey;
        
        var updatedWriteOff = await writeOffsService.UpdateAsync(writeOff, cancellationToken);
        
        if (updatedWriteOff is null)
            throw new InvalidOperationException("Failed to update WriteOff.");
        
        return true;
    }
    
    private async Task UpdateItemWarehouseAsync(WriteOff writeOff, CancellationToken cancellationToken)
    {
        var existingItem = await itemWarehousesService.Get(x =>
                x.WarehouseId == writeOff.WarehouseId &&
                (writeOff.BinLocationId == null || x.BinLocationId == writeOff.BinLocationId) &&
                (writeOff.BinLocationCellId == null || writeOff.BinLocationCellId == x.BinLocationCellId))
            .FirstOrDefaultAsync(cancellationToken);
            
        if (existingItem is null)
            throw new InvalidOperationException("Item warehouse not found for the specified write-off.");
        
        // Update the warehouse quantity
        existingItem.OnHand -= writeOff.Quantity;
        await itemWarehousesService.UpdateAsync(existingItem, cancellationToken);
    }
    
}