using AutoMapper;
using Darian.Service.Application.Common.CashTransactions.Services;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.Common.Invoices.Commands;
using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Application.DTOs.Invoices;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Invoices.CommandHandlers;

public class CreateInvoiceCommandHandler(
    IMapper mapper,
    IInvoicesService invoicesService,
    ApplicationDbContext context,
    IClientsService companiesService,
    IItemsService siteUsersService,
    IUserService userService,
    ICashTransactionService cashTransactionService
    ) : ICommandHandler<CreateInvoiceCommand, (Invoice invoice, RequestWarningGetDto? warning)>
{
    public async Task<(Invoice invoice, RequestWarningGetDto? warning)> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var isTransaction = false;

        var client = await companiesService.GetByIdAsync(request.InvoiceCreateDto.ClientId, cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException($"Client with id {request.InvoiceCreateDto.ClientId} not found.");
        var user = await userService.GetById(request.InvoiceCreateDto.UserId, cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException($"User with ID '{request.InvoiceCreateDto.UserId} is not found.'");
        var status = await context.InvoiceStatuses.AnyAsync(entity => entity.Id == request.InvoiceCreateDto.InvoiceStatusId);
        if (!status) throw new InvalidOperationException($"Invoice status with ID '{request.InvoiceCreateDto.InvoiceStatusId}' is not found.");

        var warning = (RequestWarningGetDto?)default;
        var items = siteUsersService.Get();
        var invoice = mapper.Map<Invoice>(request.InvoiceCreateDto);
        var methodResult = await EnsureAvailableQuantityAsync(request.InvoiceCreateDto.DocumentLines, cancellationToken);
        var maxDocNum = context.Invoices.Max(i => (int?)i.DocNum) ?? 0;

        await context.Database.BeginTransactionAsync(cancellationToken);

        invoice.DocNum = maxDocNum + 1;
        invoice.CreatedTime = new DateTimeOffset(DateTime.UtcNow.AddHours(5));
        invoice.DocStatus = EDocStatus.Open;
        invoice.DocDueDate = request.InvoiceCreateDto.DocDueDate ?? new DateTimeOffset(DateTime.UtcNow.AddHours(5));

        foreach (var line in invoice.DocumentLines)
        {
            if (!items.Any(siteUser => siteUser.Id == line.ItemId))
                throw new InvalidOperationException(
                    $"Item with id {line.ItemId} not found for invoice line {line.LineNum}.");

            line.LineTotal = invoice.DocCurrency == ECurrency.USD ? line.Quantity * line.Price : line.Quantity * (line.Price / invoice.DocRate);
            line.LineTotalFc = invoice.DocCurrency == ECurrency.USD ? line.Quantity * line.Price * invoice.DocRate : line.Quantity * line.Price;
        }

        invoice.DocTotal = invoice.DocumentLines.Sum(line => line.LineTotal);
        invoice.DocTotalFc = invoice.DocumentLines.Sum(line => line.LineTotalFc);

        if (invoice.InvoiceStatusId == 2)
        {
            foreach (var result in methodResult)
            {
                result.item.OnHand -= result.line.Quantity;
            }

            if (user.CashAccount is not null)
            {
                //user.CashAccount.Balance += invoice.DocTotalFc;
                isTransaction = true;
            }

            else warning = new RequestWarningGetDto();
        }

        var createdInvoice = await invoicesService.CreateAsync(invoice, cancellationToken);

        var transactionLine = new CashAccountTransactionCreateDto()
        {
            Amount = invoice.DocTotalFc,
            CashAccountId = user.CashAccount.Id,
            SourceTypeId = invoice.Id,
            SourceType = ESourceType.Invoice,
            TransactionType = ETransactionType.InFlow,
            UserId = user.Id,
        };
        await cashTransactionService.AddLineAsync(transactionLine, saveChanges: true, cancellationToken: cancellationToken);

        await context.Database.CommitTransactionAsync(cancellationToken);
        if (createdInvoice is null)
            throw new InvalidOperationException("Failed to create invoice.");
        createdInvoice.User = null;

        return (createdInvoice, warning);
    }

    private async Task<List<(ItemWarehouse item, InvoiceLineCreateDto line)>> EnsureAvailableQuantityAsync(ICollection<InvoiceLineCreateDto> invoiceLines, CancellationToken cancellationToken)
    {
        var lines = new List<(ItemWarehouse item, InvoiceLineCreateDto line)>();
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