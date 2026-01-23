using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetServicesStatisticsByItemQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetServicesStatisticsByItemQuery, ServicesStatisticsByItemGetDto>
{
    public async Task<ServicesStatisticsByItemGetDto> Handle(GetServicesStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        var itemsQuery = dbContext.Items.AsNoTracking().AsQueryable();

        Expression<Func<ClientRequest, bool>> requestFilter = client =>
            (request.FromDocDate == null || client.DocDate >= request.FromDocDate) &&
            (request.ToDocDate == null || client.DocDate <= request.ToDocDate) &&
            (request.FromDocDueDate == null || client.DueDate >= request.FromDocDueDate) &&
            (request.ToDocDueDate == null || client.DueDate <= request.ToDocDueDate) &&
            (request.IsCanceled == null || client.IsCanceled == request.IsCanceled);

        var query = itemsQuery
            .Select(entity => new ServicesStatisticsByItemGetDtoLine()
            {
                ItemId = entity.Id,
                ItemCode = entity.Code,
                BrandId = entity.BrandId,
                Brand = entity.Brand.Name,
                GroupId = entity.GroupId,
                Group = entity.Group.Name,
                Model = entity.ItemModel != null ? entity.ItemModel.Name : entity.Model,
                TotalServiceCount = entity.ClientRequests.AsQueryable().Where(requestFilter).Count(),
                TotalServicesPrice = entity.ClientRequests.AsQueryable().Where(requestFilter).Sum(entity => entity.ServiceEntity.Price),
                Lines = entity.ClientRequests
                    .Where(client =>
                        (request.FromDocDate == null || client.DocDate >= request.FromDocDate) &&
                        (request.ToDocDate == null || client.DocDate <= request.ToDocDate) &&
                        (request.FromDocDueDate == null || client.DueDate >= request.FromDocDueDate) &&
                        (request.ToDocDueDate == null || client.DueDate <= request.ToDocDueDate) &&
                        (request.IsCanceled == null || client.IsCanceled == request.IsCanceled))
                    .Select(client => new ServicesStatisticsByItemGetDtoLineByService()
                    {
                        ServiceId = client.ServiceId,
                        ServiceCode = client.ServiceEntity.Code,
                        ServiceName = client.ServiceEntity.Name,
                        ServiceGroupId = client.ServiceEntity.ServiceGroupId,
                        ServiceGroup = client.ServiceEntity.ServiceGroup.Name,
                        ServicePrice = client.ServiceEntity.Price,
                        ServiceTypeId = client.ServiceEntity.ServiceTypeId,
                        ServiceType = client.ServiceEntity.ServiceType.Name,
                        IsCanceled = client.IsCanceled,
                    })
            });

        query = query
            .Where(entity => entity.Lines.Count() > 0)
            .ApplyFilter(request);

        if (request.ItemId is not null)
            query = query.Where(entity => entity.ItemId == request.ItemId);

        if (request.ItemCode is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.ItemCode, $"%{request.ItemCode}%"));

        if (request.BrandId is not null)
            query = query.Where(entity => entity.BrandId == request.BrandId);

        if (request.Brand is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Brand, $"%{request.Brand}%"));

        if (request.Model is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Model, $"%{request.Model}%"));

        if (request.GroupId is not null)
            query = query.Where(entity => entity.GroupId == request.GroupId);

        if (request.Group is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Group, $"%{request.Group}%"));

        var result = new ServicesStatisticsByItemGetDto();

        result.Lines = await query.ToListAsync(cancellationToken);
        result.TotalServicesCount = result.Lines.Sum(entity => entity.TotalServiceCount);
        result.TotalServicesPrice = result.Lines.Sum(entity => entity.TotalServicesPrice) ?? 0;

        return result;
    }
}
