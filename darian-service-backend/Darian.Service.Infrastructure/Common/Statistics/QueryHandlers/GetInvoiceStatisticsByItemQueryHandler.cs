using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetInvoiceStatisticsByItemQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetInvoiceStatisticsByItemQuery, InvoiceStatisticsByItemGetDto>
{
    //public async Task<InvoiceStatisticsByItemGetDto> Handle(GetInvoiceStatisticsByItemQuery request, CancellationToken cancellationToken)
    //{
    //    var invoices = dbContext.Invoices.AsQueryable();
    //    var lines = dbContext.InvoiceLines.AsQueryable();
    //    var items = dbContext.Items.Where(entity => entity.InvoiceLines.Count > 0);

    //    Expression<Func<Invoice, bool>> invoicePredicate = entity => (request.IsCanceled == null || request.IsCanceled == entity.IsCanceled)
    //            && (request.FromDocDate == null || request.FromDocDate.Value.ToDateTime(TimeOnly.MaxValue) <= entity.DocDate)
    //            && (request.ToDocDate == null || request.ToDocDate.Value.ToDateTime(TimeOnly.MaxValue) >= entity.DocDate)
    //            && (request.FromDocDueDate == null || request.FromDocDueDate.Value.ToDateTime(TimeOnly.MaxValue) <= entity.DocDueDate)
    //            && (request.ToDocDueDate == null || request.ToDocDueDate.Value.ToDateTime(TimeOnly.MaxValue) >= entity.DocDueDate)
    //            && (request.ItemType == null || entity.DocumentLines.Any(line => line.Item.ItemType == request.ItemType));

    //    Expression<Func<InvoiceLines, bool>> linesPredicate = entity => (request.IsCanceled == null || request.IsCanceled == entity.IsCanceled)
    //            && (request.FromDocDate == null || request.FromDocDate.Value.ToDateTime(TimeOnly.MaxValue) <= entity.Invoice.DocDate)
    //            && (request.ToDocDate == null || request.ToDocDate.Value.ToDateTime(TimeOnly.MaxValue) >= entity.Invoice.DocDate)
    //            && (request.FromDocDueDate == null || request.FromDocDueDate.Value.ToDateTime(TimeOnly.MaxValue) <= entity.Invoice.DocDueDate)
    //            && (request.ToDocDueDate == null || request.ToDocDueDate.Value.ToDateTime(TimeOnly.MaxValue) >= entity.Invoice.DocDueDate)
    //            && (request.ItemType == null || request.ItemType == entity.Item.ItemType);

    //    Expression<Func<Item, bool>> itemPredicate = entity => (request.IsCanceled == null || entity.InvoiceLines.Any(entity => entity.Invoice.IsCanceled == request.IsCanceled))
    //            && (request.FromDocDate == null || entity.InvoiceLines.Any(entity => entity.Invoice.DocDate >= request.FromDocDate.Value.ToDateTime(TimeOnly.MinValue)))
    //            && (request.ToDocDate == null || entity.InvoiceLines.Any(entity => entity.Invoice.DocDate <= request.ToDocDate.Value.ToDateTime(TimeOnly.MinValue)))
    //            && (request.FromDocDueDate == null || entity.InvoiceLines.Any(entity => entity.Invoice.DocDueDate >= request.FromDocDueDate.Value.ToDateTime(TimeOnly.MinValue)))
    //            && (request.ToDocDueDate == null || entity.InvoiceLines.Any(entity => entity.Invoice.DocDueDate <= request.ToDocDueDate.Value.ToDateTime(TimeOnly.MinValue)))
    //            && (request.ItemType == null || entity.InvoiceLines.Any(line => line.Item.ItemType == request.ItemType));

    //    invoices = invoices.Where(invoicePredicate);
    //    lines = lines.Where(linesPredicate);

    //    var response = new InvoiceStatisticsByItemGetDto
    //    {
    //        TotalInvoicePrice = await invoices.SumAsync(entity => entity.DocTotal),
    //        TotalInvoiceCount = await invoices.CountAsync(),
    //        TotalOpenInvoiceCount = await invoices.CountAsync(entity => entity.DocStatus == EDocStatus.Open),
    //        TotalClosedInvoiceCount = await invoices.CountAsync(entity => entity.DocStatus == EDocStatus.Close),
    //        TotalInvoiceLinePrice = await lines.SumAsync(entity => entity.LineTotal),
    //        TotalInvoiceLineCount = await lines.CountAsync(),
    //        TotalOpenInvoiceLineCount = await lines.CountAsync(entity => entity.Invoice.DocStatus == EDocStatus.Open),
    //        TotalClosedInvoiceLineCount = await lines.CountAsync(entity => entity.Invoice.DocStatus == EDocStatus.Close),
    //        TotalItemsCount = await items.CountAsync(),
    //        Lines = await lines
    //    .GroupBy(l => new
    //    {
    //        l.ItemId,
    //        l.Item.Code,
    //        l.Item.ItemType,
    //        BrandId = l.Item.BrandId,
    //        Brand = l.Item.Brand != null ? l.Item.Brand.Name : null,
    //        GroupId = l.Item.GroupId,
    //        Group = l.Item.Group != null ? l.Item.Group.Name : null,
    //        ModelId = l.Item.ItemModelId,
    //        Model = l.Item.ItemModel != null ? l.Item.ItemModel.Name : null,
    //        l.Item.TypeOfGood
    //    })
    //    .Select(g => new InvoiceStatisticsByItemGetDtoLine
    //    {
    //        ItemId = g.Key.ItemId,
    //        ItemCode = g.Key.Code,
    //        ItemType = g.Key.ItemType.ToString(),
    //        BrandId = g.Key.BrandId,
    //        Brand = g.Key.Brand,
    //        GroupId = g.Key.GroupId,
    //        Group = g.Key.Group,
    //        ModelId = g.Key.ModelId,
    //        Model = g.Key.Model,
    //        TypeOfGood = g.Key.TypeOfGood,
    //        ItemCount = g.Count(),

    //        TotalInvoiceLinePrice = g.Sum(x => x.LineTotal),
    //        TotalInvoiceLineCount = g.Count(),

    //        TotalOpenInvoiceLineCount = g.Count(x => x.Invoice.DocStatus == EDocStatus.Open),
    //        TotalClosedInvoiceLineCount = g.Count(x => x.Invoice.DocStatus == EDocStatus.Close),

    //        // Har bir item nechta invoice’da qatnashganligini hisoblash
    //        TotalInvoiceCount = g.Select(x => x.InvoiceId).Distinct().Count(),
    //        TotalOpenInvoiceCount = g.Select(x => x.Invoice).Where(i => i.DocStatus == EDocStatus.Open).Select(i => i.Id).Distinct().Count(),
    //        TotalClosedInvoiceCount = g.Select(x => x.Invoice).Where(i => i.DocStatus == EDocStatus.Close).Select(i => i.Id).Distinct().Count(),

    //        TotalInvoicePrice = g.Select(x => x.Invoice).Distinct().Sum(i => i.DocTotal)
    //    })
    //    .ToListAsync(cancellationToken)
    //    };

    //    return response;
    //}
    #region
    public async Task<InvoiceStatisticsByItemGetDto> Handle(GetInvoiceStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        // BIRTA KATTA QUERY BILAN BARCHASINI OLISH

        var lines = dbContext.InvoiceLines
            .AsNoTracking();

        if (request.FromDocDate is not null)
            lines = lines.Where(entity => entity.Invoice.DocDate >= request.FromDocDate.Value.ToDateTime(TimeOnly.MinValue));

        if (request.ToDocDate is not null)
            lines = lines.Where(entity => entity.Invoice.DocDate <= request.ToDocDate.Value.ToDateTime(TimeOnly.MinValue));

        if (request.FromDocDueDate is not null)
            lines = lines.Where(entity => entity.Invoice.DocDueDate >= request.FromDocDueDate.Value.ToDateTime(TimeOnly.MinValue));

        if (request.ToDocDueDate is not null)
            lines = lines.Where(entity => entity.Invoice.DocDueDate <= request.ToDocDueDate.Value.ToDateTime(TimeOnly.MinValue));

        if (request.IsCanceled is not null)
            lines = lines.Where(entity => entity.Invoice.IsCanceled == request.IsCanceled);

        var result = await lines.Where(il => request.ItemType == null || il.Item.ItemType == request.ItemType)
            .GroupBy(il => new
            {
                il.ItemId,
                ItemCode = il.Item.Code,
                ItemType = il.Item.ItemType,
                BrandId = il.Item.BrandId,
                Brand = il.Item.Brand != null ? il.Item.Brand.Name : null,
                GroupId = il.Item.GroupId,
                Group = il.Item.Group != null ? il.Item.Group.Name : null,
                ModelId = il.Item.ItemModelId,
                Model = il.Item.ItemModel != null ? il.Item.ItemModel.Name : null,
                TypeOfGood = il.Item.TypeOfGood
            })
            .Select(g => new
            {
                Key = g.Key,

                TotalInvoicePrice = g.Select(il => il.Invoice.DocTotal).Distinct().Sum(),

                // TO'G'RILANGAN - Invoice count lar uchun DISTINCT
                TotalInvoiceCount = g.Select(il => il.Invoice.Id).Distinct().Count(),
                TotalOpenInvoiceCount = g.Where(il => il.Invoice.DocStatus == EDocStatus.Open)
                                      .Select(il => il.Invoice.Id).Distinct().Count(),
                TotalClosedInvoiceCount = g.Where(il => il.Invoice.DocStatus == EDocStatus.Close)
                                        .Select(il => il.Invoice.Id).Distinct().Count(),

                TotalInvoiceLinePrice = g.Select(il => il.LineTotal).Distinct().Sum(),

                // Line count lar to'g'ri
                TotalInvoiceLineCount = g.Count(),
                TotalOpenInvoiceLineCount = g.Count(il => il.Invoice.DocStatus == EDocStatus.Open),
                TotalClosedInvoiceLineCount = g.Count(il => il.Invoice.DocStatus == EDocStatus.Close),

                // Total hisoblar uchun
                AllInvoiceIds = g.Select(il => il.Invoice.Id).Distinct(),
                OpenInvoiceIds = g.Where(il => il.Invoice.DocStatus == EDocStatus.Open)
                                .Select(il => il.Invoice.Id).Distinct(),
                ClosedInvoiceIds = g.Where(il => il.Invoice.DocStatus == EDocStatus.Close)
                                  .Select(il => il.Invoice.Id).Distinct(),

                // Yangi: ItemCount (quantity yig'indisi)
                ItemCount = g.Sum(il => il.Quantity)
            })
            .ApplyFilter(request)
            .ToListAsync(cancellationToken);

        // UMUMIY STATISTIKANI HISOBLASH - TO'G'RI
        var allInvoiceIds = new HashSet<int>();
        var openInvoiceIds = new HashSet<int>();
        var closedInvoiceIds = new HashSet<int>();

        foreach (var item in result)
        {
            allInvoiceIds.UnionWith(item.AllInvoiceIds);
            openInvoiceIds.UnionWith(item.OpenInvoiceIds);
            closedInvoiceIds.UnionWith(item.ClosedInvoiceIds);
        }

        var dto = new InvoiceStatisticsByItemGetDto
        {
            Lines = result.Select(s => new InvoiceStatisticsByItemGetDtoLine
            {
                ItemId = s.Key.ItemId,
                ItemCode = s.Key.ItemCode,
                ItemType = s.Key.ItemType.ToString(),
                BrandId = s.Key.BrandId,
                Brand = s.Key.Brand,
                GroupId = s.Key.GroupId,
                Group = s.Key.Group,
                ModelId = s.Key.ModelId,
                Model = s.Key.Model,
                TypeOfGood = s.Key.TypeOfGood,
                TotalInvoiceCount = s.TotalInvoiceCount,
                TotalOpenInvoiceCount = s.TotalOpenInvoiceCount,
                TotalClosedInvoiceCount = s.TotalClosedInvoiceCount,
                TotalInvoiceLineCount = s.TotalInvoiceLineCount,
                TotalOpenInvoiceLineCount = s.TotalOpenInvoiceLineCount,
                TotalClosedInvoiceLineCount = s.TotalClosedInvoiceLineCount,
                ItemCount = s.ItemCount,  // Yangi qo'shildi
                TotalInvoiceLinePrice = s.TotalInvoiceLinePrice,
            }),

            // TOTAL LAR - TO'G'RI HISOBLANADI
            TotalInvoiceCount = allInvoiceIds.Count,
            TotalOpenInvoiceCount = openInvoiceIds.Count,
            TotalClosedInvoiceCount = closedInvoiceIds.Count,
            TotalInvoiceLineCount = result.Sum(x => x.TotalInvoiceLineCount),
            TotalOpenInvoiceLineCount = result.Sum(x => x.TotalOpenInvoiceLineCount),
            TotalClosedInvoiceLineCount = result.Sum(x => x.TotalClosedInvoiceLineCount),
            TotalInvoicePrice = result.Sum(x => x.TotalInvoicePrice),
        };

        dto.TotalItemsCount = dto.Lines.Sum(entity => entity.ItemCount);

        return dto;
    }
    #endregion
}
