using AutoMapper;
using Darian.Service.Application.Common.Specifications.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Specifications.CommandHandlers;

public class CreateSpecificationCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateSpecificationCommand, Specification>
{
    public async Task<Specification> Handle(CreateSpecificationCommand request, CancellationToken cancellationToken)
    {
        var specification = mapper.Map<Specification>(request.CreateDto);
        specification.Quantity = 1;

        await EnsureItemsExistsAsync(specification);

        await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await dbContext.Set<Specification>().AddAsync(specification);
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        return specification;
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
            .Where(entity => entity.Id == specification.ItemId && entity.ItemType == EItemType.Product)
            .FirstOrDefault()
            ?? throw new InvalidOperationException($"The product is not found with ID {specification.ItemId}");

        itemIdsInLine.Remove(product.Id);
        validItems.Remove(product);

        // checking the other items is detail
        var detailIds = validItems
            .Where(entity => entity.ItemType == EItemType.Detail)
            .Select(entity => entity.Id)
            .ToList();

        var invalidItemIds = itemIdsInLine.Except(detailIds).ToList();
        if (invalidItemIds.Any())
            throw new InvalidOperationException($"The following ItemIds either do not exist or are not of type 'Detail': {string.Join(", ", invalidItemIds)}");
    }
}