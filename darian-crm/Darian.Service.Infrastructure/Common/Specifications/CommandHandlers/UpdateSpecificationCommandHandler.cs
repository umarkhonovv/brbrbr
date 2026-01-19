using AutoMapper;
using Darian.Service.Application.Common.Specifications.Commands;
using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Domain.Enums;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Specifications.CommandHandlers;

public class UpdateSpecificationCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext,
    IUserContext userContext
    ) : ICommandHandler<UpdateSpecificationCommand, Specification>
{
    public async Task<Specification> Handle(UpdateSpecificationCommand request, CancellationToken cancellationToken)
    {
        var specification = mapper.Map<Specification>(request.UpdateDto);
        specification.Quantity = 1;

        var existSpecification = await dbContext
            .Set<Specification>()
            .Where(entity => entity.Id == specification.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException($"The specification is not found with ID {specification.Id}");

        var log = new AuditLog
        {
            EntityId = request.UpdateDto.Id,
            EntityType = nameof(Specification),
            ModifiedTime = DateTimeOffset.UtcNow,
            ModifiedById = userContext.GetRequiredUserId(),
            OldValueJson = await GetChanges(request.UpdateDto.Id)
        };

        await EnsureItemsExistsAsync(specification, cancellationToken);

        await dbContext.Database.BeginTransactionAsync(cancellationToken);
        if (existSpecification.ItemId != specification.ItemId)
        {
            existSpecification.Item = default;
            existSpecification.ItemId = specification.ItemId;
        }
        existSpecification.Quantity = specification.Quantity;

        // update specification lines
        var updateLineIds = specification.Lines.Select(line => line.Id).ToList();
        var toDelete = await dbContext.Set<SpecificationLine>()
            .Where(entity => entity.SpecificationId == existSpecification.Id && !updateLineIds.Contains(entity.Id))
            .ToListAsync(cancellationToken);
        dbContext.RemoveRange(toDelete);

        existSpecification.Lines = specification.Lines;

        await dbContext.SaveChangesAsync(cancellationToken);

        log.NewValueJson = await GetChanges(request.UpdateDto.Id);
        await dbContext.AuditLogs.AddAsync(log, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        return existSpecification;
    }

    private async Task<string> GetChanges(int id)
    {
        var spec = await dbContext
            .Set<Specification>()
            .Where(entity => entity.Id == id)
            .Include(entity => entity.Item)
            .Include(entity => entity.Assets)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Item)
            .AsNoTracking()
            .FirstOrDefaultAsync();

        var specDto = mapper.Map<SpecificationGetDto>(spec);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true
        };
        var value = JsonSerializer.Serialize(specDto, options);

        return value;
    }

    private async Task EnsureItemsExistsAsync(Specification specification, CancellationToken cancellationToken = default)
    {
        // getting all items with one query
        var itemIdsInLine = specification.Lines.Select(line => line.ItemId).ToList();
        itemIdsInLine.Add(specification.ItemId);

        var validItems = await dbContext
            .Set<Item>()
            .Where(entity => itemIdsInLine.Contains(entity.Id))
            .ToListAsync(cancellationToken);

        // checking specification item is product and remove product from items
        var product = validItems
                          .FirstOrDefault(entity => entity.Id == specification.ItemId && entity.ItemType == EItemType.Product)
                      ?? throw new InvalidOperationException($"The product is not found with ID {specification.ItemId}");

        itemIdsInLine.Remove(product.Id);
        validItems.Remove(product);

        // checking the other items is @detail
        var detailIds = validItems
            .Where(entity => entity.ItemType == EItemType.Detail)
            .Select(entity => entity.Id)
            .ToList();

        var invalidItemIds = itemIdsInLine.Except(detailIds).ToList();
        if (invalidItemIds.Any())
            throw new InvalidOperationException($"The following ItemIds either do not exist or are not of type 'Detail': {string.Join(", ", invalidItemIds)}");
    }
}