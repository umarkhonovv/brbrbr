using AutoMapper;
using Darian.Service.Application.Common.Items.Events;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.Common.PurchaseDocuments;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.DTOs.PurchaseDocuments;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Purchases;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.PurchaseDocuments;

public class PurchaseInvoicesService(
    IEntityRepositoryBase<PurchaseDocument, ApplicationDbContext> repository,
    IMediator mediator,
    IPurchaseDeliveryNotesService purchaseOrdersService,
    IMapper mapper,
    IItemsService itemsService,
    IWarehousesService warehousesService,
    IBinLocationsService binLocationsService,
    IBinLocationCellsService binLocationCellsService,
    ApplicationDbContext applicationDbContext) : IPurchaseInvoicesService
{
    public async Task<List<PurchaseDocumentGetDto>> Get(PurchasesFilterModel purchasesFilter, CancellationToken cancellationToken)
    {
        var query = applicationDbContext.PurchaseDocuments
            .Include(x => x.Supplier)
            .Include(x => x.DocumentLines)
            .ThenInclude(x => x.Item)
            .ThenInclude(x => x.Brand)
            .Include(x => x.DocumentLines)
            .ThenInclude(x => x.Item)
            .ThenInclude(x => x.Group)
            .Include(x => x.DocumentLines)
            .ThenInclude(x => x.Warehouse)
            .Include(x => x.DocumentLines)
            .ThenInclude(x => x.BinLocation)
            .Include(x => x.DocumentLines)
            .ThenInclude(x => x.BinLocationCell)
            .Where(x => x.DocObjectType == EDocObjectType.PurchaseInvoice);


        if (!string.IsNullOrWhiteSpace(purchasesFilter.SupplierName))
            query = query.Where(x => x.Supplier.Name!.ToLower().Contains(purchasesFilter.SupplierName.ToLower()));

        if (purchasesFilter.Status is not null)
            query = query.Where(x => x.DocStatus == purchasesFilter.Status.Value);

        if (purchasesFilter.DocDate.HasValue)
            query = query.Where(x => x.DocDate == purchasesFilter.DocDate.Value);

        if (purchasesFilter.DocDueDate.HasValue)
            query = query.Where(x => x.DocDueDate == purchasesFilter.DocDueDate.Value);


        query = query.OrderByDescending(x => x.Id).Skip(purchasesFilter.Skip * purchasesFilter.PageSize).Take(purchasesFilter.PageSize);


        return await query
            .Select(x => new PurchaseDocumentGetDto
            {
                Id = x.Id,
                DocNum = x.DocNum,
                DocDate = x.DocDate,
                DocDueDate = x.DocDueDate,
                Comments = x.Comments,
                DocStatus = x.DocStatus,
                DocTotal = x.DocTotal,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier.Name!,
                DocumentLines = x.DocumentLines.Select(line => new PurchaseDocumentLinesGetDto
                {
                    Id = line.Id,
                    PurchaseDocumentId = line.PurchaseDocumentId,
                    LineNum = line.LineNum,
                    ItemId = line.ItemId,
                    ItemBrand = line.Item.Brand != null ? line.Item.Brand.Name : null,
                    ItemGroup = line.Item.Group != null ? line.Item.Group.Name : null,
                    ItemModel = line.Item.ItemModel != null ? line.Item.ItemModel.Name : null,
                    Quantity = line.Quantity,
                    Price = line.Price,
                    BaseType = line.BaseType,
                    BaseId = line.BaseId,
                    BaseLineId = line.BaseLineId,
                    OpenQuantity = line.OpenQuantity,
                    Currency = line.Currency,
                    WarehouseId = line.WarehouseId,
                    WarehouseName = line.Warehouse.Name,
                    BinLocationId = line.BinLocationId,
                    BinLocationName = line.BinLocation != null ? line.BinLocation.Name : null,
                    BinLocationCellId = line.BinLocationCellId,
                    BinLocationCellName = line.BinLocationCell != null ? line.BinLocationCell.Name : null,
                    LineTotal = line.LineTotal,
                    LineStatus = line.LineStatus
                }).ToList()
            }).ToListAsync(cancellationToken);
    }

    public async Task<PurchaseDocument?> CreateAsync(PurchaseDocumentCreateDto purchaseDocumentCreateDto,
        CancellationToken cancellationToken = default)
    {
        var purchaseDocument = mapper.Map<PurchaseDocument>(purchaseDocumentCreateDto);

        if (purchaseDocument.DocumentLines.Count == 0)
            throw new ArgumentException("Purchase Document must have at least one line.");

        var purchaseDeliveryNote = new PurchaseDocument();

        if (purchaseDocument.DocumentLines.All(line => line.BaseId != null))
        {
            purchaseDeliveryNote =
                await purchaseOrdersService.GetByIdAsync((int)purchaseDocument.DocumentLines.First().BaseId!, cancellationToken);

            if (purchaseDeliveryNote == null)
                throw new ArgumentException(
                    $"Purchase Delivery Note with ID {purchaseDocument.DocumentLines.First().BaseId} does not exist.");

            if (purchaseDeliveryNote.DocObjectType != EDocObjectType.PurchaseDeliveryNote)
                throw new ArgumentException(
                    $"Document with ID {purchaseDocument.DocumentLines.First().BaseId} is not a Purchase Delivery Note.");

            if (purchaseDeliveryNote.DocStatus != EDocStatus.Open)
                throw new ArgumentException(
                    $"Purchase Delivery Note with ID {purchaseDocument.DocumentLines.First().BaseId} is not in Open status.");

            // Ensure all lines reference the same base document
            if (purchaseDocument.DocumentLines.Any(line => line.BaseId != purchaseDocument.DocumentLines.First().BaseId))
                throw new ArgumentException("All lines must reference the same base document.");
        }

        var supplier = await applicationDbContext.Suppliers.FirstOrDefaultAsync(s => s.Id == purchaseDocument.SupplierId,
            cancellationToken);

        if (supplier == null)
            throw new ArgumentException($"Supplier with ID {purchaseDocument.SupplierId} does not exist.");

        //Check each line's item, warehouse, bin location, and bin location cell existence

        foreach (var line in purchaseDocument.DocumentLines)
        {
            var purchaseOrderDocumentLine = purchaseDeliveryNote.DocumentLines.FirstOrDefault(x => x.Id == line.BaseLineId);

            var item = await itemsService.GetByIdAsync(line.ItemId, cancellationToken);
            if (item == null)
                throw new ArgumentException($"Item with ID {line.ItemId} does not exist.");

            var warehouse = await warehousesService.GetByIdAsync(line.WarehouseId, cancellationToken);
            if (warehouse == null)
                throw new ArgumentException($"Warehouse with ID {line.WarehouseId} does not exist.");

            line.LineTotal = line.Quantity * line.Price;
            line.LineStatus = EDocStatus.Open;
            line.OpenQuantity = line.Quantity;

            if (purchaseOrderDocumentLine is null)
                continue;

            purchaseOrderDocumentLine.OpenQuantity -= line.Quantity;

            if (purchaseOrderDocumentLine.OpenQuantity < 0)
                throw new ArgumentException($"Open quantity for line {line.LineNum} exceeds the available quantity in the Purchase Order.");

            purchaseOrderDocumentLine.LineStatus = purchaseOrderDocumentLine.OpenQuantity == 0 ? EDocStatus.Close : EDocStatus.Open;


            if (line.BinLocationId is null)
                continue;

            var binLocation = await binLocationsService.GetByIdAsync((int)line.BinLocationId, cancellationToken);
            if (binLocation == null || binLocation.WarehouseId != line.WarehouseId)
                throw new ArgumentException(
                    $"Bin Location with ID {line.BinLocationId} does not exist or does not belong to Warehouse with ID {line.WarehouseId}.");

            if (line.BinLocationCellId is null)
                continue;

            var binLocationCell = await binLocationCellsService.GetByIdAsync((int)line.BinLocationCellId, cancellationToken);
            if (binLocationCell == null || binLocationCell.BinLocationId != line.BinLocationId)
                throw new ArgumentException(
                    $"Bin Location Cell with ID {line.BinLocationCellId} does not exist or does not belong to Bin Location with ID {line.BinLocationId}.");
        }

        purchaseDocument.DocObjectType = EDocObjectType.PurchaseInvoice;
        purchaseDocument.DocNum = await GenerateNextDocNumAsync();
        purchaseDocument.DocStatus = EDocStatus.Open;
        purchaseDocument.DocTotal = purchaseDocument.DocumentLines.Sum(line => line.Quantity * line.Price);

        purchaseDeliveryNote.DocStatus = purchaseDeliveryNote.DocumentLines.All(line => line.OpenQuantity == 0)
            ? EDocStatus.Close
            : EDocStatus.Open;

        await repository.UpdateAsync(purchaseDeliveryNote, cancellationToken: cancellationToken);

        var result = await repository.CreateAsync(purchaseDocument, cancellationToken: cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to create purchase order.");

        await mediator.Send(new AddItemFromPurchaseInvoiceCommand(result), cancellationToken);

        return result;
    }

    public async Task<PurchaseDocument?> UpdateAsync(PurchaseDocumentUpdateDto purchaseDocument, CancellationToken cancellationToken = default)
    {
         var existingDocument = await applicationDbContext.PurchaseDocuments
            .Include(d => d.DocumentLines)
            .FirstOrDefaultAsync(d => d.Id == purchaseDocument.Id, cancellationToken);

        if (existingDocument == null)
            throw new ArgumentException($"Purchase Document with ID {purchaseDocument.Id} does not exist.");

// Update Header
        existingDocument.Comments = purchaseDocument.Comments;
        existingDocument.DocDate = purchaseDocument.DocDate;
        existingDocument.DocDueDate = purchaseDocument.DocDueDate;
        existingDocument.SupplierId = purchaseDocument.SupplierId;

// Handle DocumentLines
        foreach (var line in purchaseDocument.DocumentLines)
        {
            var existingLine = existingDocument.DocumentLines
                .FirstOrDefault(l => l.LineNum == line.LineNum);

            if (existingLine != null)
            {
                // Update existing line
                existingLine.ItemId = line.ItemId;
                existingLine.Quantity = line.Quantity;
                existingLine.Price = line.Price;
                existingLine.WarehouseId = line.WarehouseId;
                existingLine.BinLocationId = line.BinLocationId;
                existingLine.BinLocationCellId = line.BinLocationCellId;
                existingLine.LineTotal = line.Quantity * line.Price;
                existingLine.OpenQuantity = line.Quantity;
            }
            else
            {
                // Add new line
                existingDocument.DocumentLines.Add(new PurchaseDocumentLine
                {
                    LineNum = line.LineNum,
                    ItemId = line.ItemId,
                    Quantity = line.Quantity,
                    Price = line.Price,
                    WarehouseId = line.WarehouseId,
                    BinLocationId = line.BinLocationId,
                    BinLocationCellId = line.BinLocationCellId,
                    LineTotal = line.Quantity * line.Price,
                    OpenQuantity = line.Quantity
                });
            }
        }


// Remove deleted lines
        var linesToRemove = existingDocument.DocumentLines
            .Where(l => purchaseDocument.DocumentLines.All(nl => nl.LineNum != l.LineNum))
            .ToList();

        foreach (var line in linesToRemove)
        {
            applicationDbContext.PurchaseDocumentLines.Remove(line);
        }
        existingDocument.DocTotal = existingDocument.DocumentLines.Sum(x => x.LineTotal);

        await applicationDbContext.SaveChangesAsync(cancellationToken);

        return existingDocument;
    }

    public async Task<PurchaseDocument?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await applicationDbContext.PurchaseDocuments.AsNoTracking()
            .Include(x => x.DocumentLines)
            .FirstOrDefaultAsync(
                x => x.Id == id && x.DocObjectType == EDocObjectType.PurchaseInvoice,
                cancellationToken);
    }

    public Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    private async Task<int> GenerateNextDocNumAsync()
    {
        var lastCard = await applicationDbContext.PurchaseDocuments.AsNoTracking()
            .Where(x => x.DocObjectType == EDocObjectType.PurchaseInvoice)
            .OrderByDescending(c => c.DocNum)
            .Select(c => (int?)c.DocNum)
            .FirstOrDefaultAsync();

        return (lastCard ?? 0) + 1;
    }
}