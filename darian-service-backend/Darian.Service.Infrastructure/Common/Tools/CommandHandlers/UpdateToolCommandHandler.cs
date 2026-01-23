using AutoMapper;
using Darian.Service.Application.Common.Tools.Commands;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tools.CommandHandlers;

public class UpdateToolCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateToolCommand, ToolGetDto>
{
    public async Task<ToolGetDto> Handle(UpdateToolCommand request, CancellationToken cancellationToken)
    {
        var tool = await dbContext.Set<Tool>()
            .Include(entity => entity.Assets)
            .Include(entity => entity.Lines)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id)
            ?? throw new ArgumentException($"Tools with id {request.Dto.BrandId} does not exist.");

        await dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (request.Dto.BrandId is not null)
        {
            var brand = await dbContext.Set<ToolBrand>().FirstOrDefaultAsync(entity => entity.Id == request.Dto.BrandId, cancellationToken)
                ?? throw new ArgumentException($"Brand with id {request.Dto.BrandId} does not exist.");
            tool.Brand = brand;
        }
        else tool.Brand = null;

        tool.BrandId = request.Dto.BrandId;
        tool.Price = request.Dto.Price;
        tool.OnHand = request.Dto.OnHand;
        tool.Name = request.Dto.Name;

        UpdateAssets(tool, request.Dto.Assets);
        UpdateLines(tool, request.Dto.Lines);

        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        return mapper.Map<ToolGetDto>(tool);
    }

    private void UpdateAssets(Tool tool, ICollection<ToolAssetUpdateDto> assets)
    {
        var assetIds = assets.Where(entity => entity.Id > 0).Select(entity => entity.Id).ToHashSet();
        var newAssets = assets.Where(entity => entity.Id == 0)
            .Select(entity => new ToolAsset { Key = entity.Key, ToolId = tool.Id }).ToList();

        var assetsToRemove = tool.Assets.Where(a => !assetIds.Contains(a.Id)).ToList();
        foreach (var asset in assetsToRemove)
        {
            tool.Assets.Remove(asset);
        }

        var addedAssets = new List<ToolAsset>();
        foreach (var asset in assets.Where(entity => entity.Id > 0))
        {
            var exist = dbContext.Set<ToolAsset>().FirstOrDefault(entity => entity.Id == asset.Id);
            if (exist is not null)
                exist.Key = asset.Key;
            else
                dbContext.ToolAssets.Add(new ToolAsset { Key = asset.Key, ToolId = tool.Id });
        }

        foreach (var asset in newAssets)
        {
            tool.Assets.Add(new ToolAsset { Key = asset.Key, ToolId = tool.Id });
        }
    }

    private void UpdateLines(Tool tool, ICollection<ToolLineUpdateDto> lines)
    {
        var lineIds = lines.Where(entity => entity.Id > 0).Select(entity => entity.Id).ToHashSet();
        var newLines = lines.Where(entity => entity.Id == 0)
            .Select(entity => new ToolLine { Quantity = entity.Quantity, WorkerId = entity.WorkerId }).ToList();

        var linesToRemove = tool.Lines.Where(a => !lineIds.Contains(a.Id)).ToList();
        foreach (var line in linesToRemove)
        {
            //tool.OnHand += line.Quantity;
            dbContext.ToolLines.Remove(line);
        }

        foreach (var line in lines.Where(entity => entity.Id > 0))
        {
            var exist = dbContext.Set<ToolLine>().FirstOrDefault(entity => entity.Id == line.Id);
            if (exist is not null)
            {
                var existWorker = dbContext.Workers.FirstOrDefault(entity => entity.Id == line.WorkerId)
                    ?? throw new ArgumentException($"Worker is not exists with ID '{line.WorkerId}'");

                if (tool.OnHand < line.Quantity - exist.Quantity)
                    throw new ArgumentException("Quantity cannot exceed the available stock.");

                //tool.OnHand = tool.OnHand - line.Quantity + exist.Quantity;
                exist.Quantity = line.Quantity;
                exist.Worker = existWorker;
            }
            else
            {
                if (tool.OnHand < line.Quantity)
                    throw new ArgumentException("Quantity cannot exceed the available stock.");

                //tool.OnHand = tool.OnHand - line.Quantity;
                tool.Lines.Add(new ToolLine { Quantity = line.Quantity, WorkerId = line.WorkerId, Tool = tool });
            }
        }

        foreach (var line in newLines)
        {
            if (tool.OnHand < line.Quantity)
                throw new ArgumentException("Quantity cannot exceed the available stock.");

            //tool.OnHand = tool.OnHand - line.Quantity;
            tool.Lines.Add(new ToolLine { Quantity = line.Quantity, WorkerId = line.WorkerId, Tool = tool });
        }
    }
}