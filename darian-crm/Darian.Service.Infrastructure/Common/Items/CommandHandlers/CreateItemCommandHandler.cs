using AutoMapper;
using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Darian.Service.Infrastructure.Common.Items.CommandHandlers;

public partial class CreateItemCommandHandler(
    IItemBrandsService itemBrandsService,
    IItemsService itemsService,
    ApplicationDbContext dbContext,
    IMapper mapper)
    : ICommandHandler<CreateItemCommand, Item>
{
    public async Task<Item> Handle(CreateItemCommand request, CancellationToken cancellationToken)
    {
        if (!request.ItemCreateDto.BrandId.HasValue)
            throw new ArgumentNullException("Brand id is required.");

        var brand = await itemBrandsService.GetBrandByIdAsync(request.ItemCreateDto.BrandId.Value, cancellationToken);

        if (brand is null)
            throw new ArgumentException($"Brand with id {request.ItemCreateDto.BrandId} does not exist.");

        var model = (ItemModel?)default;
        if (!string.IsNullOrEmpty(request.ItemCreateDto.Model))
        {
            model = await dbContext.ItemModels.FirstOrDefaultAsync(entity => entity.BrandId == brand.Id && entity.Name == request.ItemCreateDto.Model, cancellationToken)
                ?? throw new InvalidOperationException($"Item model is not found with ID '{request.ItemCreateDto.Model}'.");
        }
        else
        {
            model = await dbContext.ItemModels.FirstOrDefaultAsync(entity => entity.BrandId == request.ItemCreateDto.BrandId && entity.Name == "— — ", cancellationToken)
                ?? new ItemModel { BrandId = request.ItemCreateDto.BrandId, Name = "— — " };
        }

        var existItem = await dbContext.Items.FirstOrDefaultAsync(entity => entity.ItemType == request.ItemCreateDto.ItemType
            && entity.BrandId == request.ItemCreateDto.BrandId && entity.GroupId == request.ItemCreateDto.GroupId
            && (entity.Model == request.ItemCreateDto.Model || entity.ItemModel.Name == request.ItemCreateDto.Model));

        if (existItem is not null)
            throw new InvalidOperationException(
                $"Item with the same values already exists with ID '{existItem.Id}' CODE '{existItem.Code}'. " +
                $"GroupId: {request.ItemCreateDto.GroupId}, " +
                $"BrandId: {request.ItemCreateDto.BrandId}, " +
                $"ItemType: {request.ItemCreateDto.ItemType.ToString()}, " +
                $"Model: {request.ItemCreateDto.Model}"
                );

        var item = mapper.Map<Item>(request.ItemCreateDto);

        item.Code = await GenerateNextCodeAsync();
        item.CreatedTime = DateTime.UtcNow.AddHours(5);
        item.ItemModel = model;

        var result = await itemsService.CreateAsync(item, cancellationToken);

        if (result is null)
            throw new InvalidOperationException("Failed to create item.");

        return result;
    }

    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await itemsService.Get()
            .OrderByDescending(c => c.Code)
            .Select(c => c.Code)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
            nextNumber = int.Parse(lastCard.Substring(2)) + 1;

        return $"T-{nextNumber:D5}"; // <-- pad to 5 digits
    }

    [GeneratedRegex(@"^T-\d{5}$")] // <-- match 5 digits
    private static partial Regex MyRegex();
}