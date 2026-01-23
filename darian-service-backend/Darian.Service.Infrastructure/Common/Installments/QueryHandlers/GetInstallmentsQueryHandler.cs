using Darian.Service.Application.Common.Installments.Queries;
using Darian.Service.Application.DTOs.Installments;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Installments;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Installments.QueryHandlers;

internal class GetInstallmentsQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetInstallmentsQuery, List<InstallmentGetDto>>
{
    public Task<List<InstallmentGetDto>> Handle(GetInstallmentsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Set<Installment>().AsQueryable();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.ClientId is not null)
            query = query.Where(entity => entity.ClientId == request.Filter.ClientId);

        if (request.Filter.ItemId is not null)
            query = query.Where(entity => entity.ItemId == request.Filter.ItemId);

        if (request.Filter.UserId is not null)
            query = query.Where(entity => entity.UserId == request.Filter.UserId);

        if (request.Filter.SalesDate is not null)
            query = query.Where(entity => entity.SalesDate == request.Filter.SalesDate);

        if (request.Filter.InstallationDate is not null)
            query = query.Where(entity => entity.InstallationDate == request.Filter.InstallationDate);

        if (request.Filter.WarrantyDate is not null)
            query = query.Where(entity => entity.WarrantyDate == request.Filter.WarrantyDate);

        if (request.Filter.WorkerId is not null)
            query = query.Where(entity => entity.User.Worker != null && entity.User.Worker.Id == request.Filter.WorkerId);

        if (request.Filter.ItemName is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Item.ItemModel.Name, request.Filter.ItemName)
                || EF.Functions.ILike(entity.Item.Brand.Name, request.Filter.ItemName)
                || EF.Functions.ILike(entity.Item.Group.Name, request.Filter.ItemName));

        query = query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize);

        return query
            .Select(entity => new InstallmentGetDto
            {
                Id = entity.Id,
                ClientId = entity.ClientId,
                ClientAddress = entity.Client.Address,
                ClientCardCode = entity.Client.CardCode,
                ClientCardName = entity.Client.CardName,
                PhoneNumber = entity.Client.PhoneNumber,
                RegionId = entity.Client.RegionId,
                Region = entity.Client.Region.NameUz,
                DistrictId = entity.Client.DistrictId,
                District = entity.Client.District.NameUz,
                VillageId = entity.Client.VillageId,
                Village = entity.Client.Village!.NameUz,
                ItemId = entity.ItemId,
                ItemCode = entity.Item.Code,
                ItemBrandId = entity.Item.BrandId,
                ItemBrand = entity.Item.Brand!.Name,
                ItemGroupId = entity.Item.GroupId,
                ItemGroup = entity.Item.Group!.Name,
                ItemModelId = entity.Item.ItemModelId,
                ItemModel = entity.Item.ItemModel.Name,
                UserId = entity.UserId,
                RoleId = entity.User.RoleId,
                RoleName = entity.User.Role.Name,
                FirstName = entity.User.FirstName,
                LastName = entity.User.LastName,
                SalesDate = entity.SalesDate,
                InstallationDate = entity.InstallationDate,
                WarrantyDate = entity.WarrantyDate,
                SerialNumber = entity.SerialNumber,
                Comment = entity.Comment,
                Assets = entity.Assets.Select(entity => new InstallmentAssetGetDto { Id = entity.Id, Key = entity.Key }),
            })
            .ToListAsync(cancellationToken);
    }
}