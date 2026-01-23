using Darian.Service.Application.Common.CashTransactions.Services;
using Darian.Service.Application.Common.Invoices.Commands;
using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Invoices.CommandHandlers;

public class UpdateInvoiceCommandHandler(
    IInvoicesService invoicesService,
    IItemsService itemsService,
    ApplicationDbContext context,
    ICashTransactionService cashTransactionService
    ) : ICommandHandler<UpdateInvoiceCommand, (Invoice invoice, RequestWarningGetDto? warning)>
{
    public async Task<(Invoice invoice, RequestWarningGetDto? warning)> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await invoicesService.GetById(request.InvoiceUpdateDto.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Invoice with id {request.InvoiceUpdateDto.Id} not found.");
        var warning = (RequestWarningGetDto?)default;
        var currentStatusId = invoice.InvoiceStatusId;

        if (request.InvoiceUpdateDto.InvoiceStatusId == 1 && currentStatusId == 2)
            throw new InvalidOperationException("The invoice is already completed.");

        await context.Database.BeginTransactionAsync(cancellationToken);

        invoice.DocDueDate = request.InvoiceUpdateDto.DocDueDate;
        invoice.Comments = request.InvoiceUpdateDto.Comments;
        invoice.InvoiceStatusId = request.InvoiceUpdateDto.InvoiceStatusId;

        if (currentStatusId != 2)
        {
            foreach (var line in request.InvoiceUpdateDto.DocumentLines)
            {
                var existingLine = invoice.DocumentLines.FirstOrDefault(x => x.Id == line.Id);
                if (existingLine is null)
                {
                    var siteUSer = await itemsService.GetByIdAsync(line.ItemId, cancellationToken: cancellationToken);

                    if (siteUSer is null)
                        throw new InvalidOperationException($"SiteUser with id {line.ItemId} not found.");


                    existingLine = new InvoiceLines
                    {
                        LineNum = line.LineNum,
                        ItemId = line.ItemId,
                        WarehouseId = line.WarehouseId,
                        Quantity = line.Quantity,
                        Price = line.Price,
                        Currency = line.Currency,
                        InvoiceId = invoice.Id,
                        LineTotal = invoice.DocCurrency == ECurrency.USD ? line.Quantity * line.Price : line.Quantity * (line.Price / invoice.DocRate),
                        LineTotalFc = invoice.DocCurrency == ECurrency.USD ? line.Quantity * line.Price * invoice.DocRate : line.Quantity * line.Price
                    };

                    invoice.DocumentLines.Add(existingLine);
                }
                else
                {
                    existingLine.ItemId = line.ItemId;
                    existingLine.WarehouseId = line.WarehouseId;
                    existingLine.Quantity = line.Quantity;
                    existingLine.Price = line.Price;
                    existingLine.Currency = line.Currency;
                    existingLine.LineTotal = invoice.DocCurrency == ECurrency.USD ? line.Quantity * line.Price : line.Quantity * (line.Price / invoice.DocRate);
                    existingLine.LineTotalFc = invoice.DocCurrency == ECurrency.USD ? line.Quantity * line.Price * invoice.DocRate : line.Quantity * line.Price;
                }
            }

            invoice.DocTotal = invoice.DocumentLines.Sum(line => line.LineTotal);
            invoice.DocTotalFc = invoice.DocumentLines.Sum(line => line.LineTotalFc);
        }


        var methodResult = await EnsureAvailableQuantityAsync(invoice.DocumentLines, cancellationToken);
        if (invoice.InvoiceStatusId != currentStatusId)
        {
            foreach (var result in methodResult)
            {
                result.item.OnHand -= result.line.Quantity;
            }

            if (invoice.User?.CashAccount is not null)
            {
                //invoice.User.CashAccount.Balance += invoice.DocTotalFc;

                var transactionLine = new CashAccountTransactionCreateDto()
                {
                    Amount = invoice.DocTotalFc,
                    CashAccountId = invoice.User.CashAccount.Id,
                    SourceTypeId = invoice.Id,
                    SourceType = ESourceType.Installment,
                    TransactionType = ETransactionType.InFlow,
                    UserId = invoice.User.Id,
                };
                await cashTransactionService.AddLineAsync(transactionLine, saveChanges: false, cancellationToken: cancellationToken);
            }

            else warning = new RequestWarningGetDto();
        }

        var updatedInvoice = await invoicesService.UpdateAsync(invoice, cancellationToken);
        await context.Database.CommitTransactionAsync(cancellationToken);

        if (updatedInvoice is null)
            throw new InvalidOperationException($"Failed to update invoice with id {request.InvoiceUpdateDto.Id}.");

        return (updatedInvoice, warning);
    }

    private async Task<List<(ItemWarehouse item, InvoiceLines line)>> EnsureAvailableQuantityAsync(ICollection<InvoiceLines> invoiceLines, CancellationToken cancellationToken)
    {
        var lines = new List<(ItemWarehouse item, InvoiceLines line)>();
        foreach (var line in invoiceLines)
        {
            var availableQuantity = await context.ItemWarehouses
                .Where(entity => entity.ItemId == line.ItemId && entity.WarehouseId == line.WarehouseId)
                .FirstOrDefaultAsync(cancellationToken);

            if (availableQuantity == null || availableQuantity.OnHand < line.Quantity)
                throw new InvalidOperationException(
                    $"Not enough quantity for item ID {line.ItemId} in warehouse ID {invoiceLines.First().WarehouseId}.");

            lines.Add(new(availableQuantity, line));
        }

        return lines;
    }
}