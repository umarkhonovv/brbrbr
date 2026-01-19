using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Writeoffs;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetWriteOffStatisticsByItemQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetWriteOffStatisticsByItemQuery, List<WriteOffStatisticsByItemGetDto>>
{
    public async Task<List<WriteOffStatisticsByItemGetDto>> Handle(GetWriteOffStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Items.AsQueryable();
        var pending = new List<int> { 1, }.First();
        var completed = new List<int> { 4, }.First();
        var rejected = new List<int> { 3, }.First();
        var approved = new List<int> { 2, }.First();

        if (request.BrandId is not null)
            query = query.Where(entity => entity.BrandId == request.BrandId);

        if (request.ItemId is not null)
            query = query.Where(entity => entity.Id == request.ItemId);

        if (request.ModelId is not null)
            query = query.Where(entity => entity.ItemModelId == request.ModelId);

        if (request.ModelName is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Model, $"%{request.ModelName}%")
                || EF.Functions.ILike(entity.ItemModel.Name, $"%{request.ModelName}%"));

        Expression<Func<WriteOff, bool>> writeOffFilter = w =>
            (request.FromDocDate == null || w.DocDate >= request.FromDocDate) &&
            (request.ToDocDate == null || w.DocDate <= request.ToDocDate) &&
            (request.IsCanceled == null || w.IsCanceled == request.IsCanceled);

        query = query
            .Where(entity => entity.WriteOffs.Count > 0);
        //.OrderByDescending(entity => entity.WriteOffs.Count);
        //.Skip(request.Skip).Take(request.PageSize);

        var entities = query.Select(item => new WriteOffStatisticsByItemGetDto
        {
            ItemId = item.Id,
            ItemCode = item.Code,
            GroupId = item.GroupId,
            GroupName = item.Group != null ? item.Group.Name : null,
            BrandId = item.BrandId,
            BrandName = item.Brand != null ? item.Brand.Name : null,
            Model = item.ItemModel != null ? item.ItemModel.Name : null,

            TotalQuantity = item.WriteOffs.AsQueryable().Where(writeOffFilter).Sum(w => w.Quantity),
            TotalCount = item.WriteOffs.AsQueryable().Where(writeOffFilter).Count(),
            CompletedCount = item.WriteOffs.AsQueryable().Where(writeOffFilter).Count(w => w.WriteOffStatusId == completed),
            RejectedCount = item.WriteOffs.AsQueryable().Where(writeOffFilter).Count(w => w.WriteOffStatusId == rejected),
            PendingCount = item.WriteOffs.AsQueryable().Where(writeOffFilter).Count(w => w.WriteOffStatusId == pending),
            ApprovedCount = item.WriteOffs.AsQueryable().Where(writeOffFilter).Count(w => w.WriteOffStatusId == approved),
        });

        entities = entities.ApplyFilter(request);

        return await entities.ToListAsync(cancellationToken);
    }
}