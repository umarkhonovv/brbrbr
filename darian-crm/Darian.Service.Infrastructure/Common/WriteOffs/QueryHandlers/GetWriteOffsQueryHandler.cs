using Darian.Service.Application.Common.WriteOffs.Queries;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Infrastructure.Common.WriteOffs.QueryHandlers;

public class GetWriteOffsQueryHandler(IWriteOffsService writeOffsService) : IQueryHandler<GetWriteOffsQuery, List<WriteOffGetDto>>
{
    public Task<List<WriteOffGetDto>> Handle(GetWriteOffsQuery request, CancellationToken cancellationToken)
    {
        var query = writeOffsService.Get();

        if (request.FilterModel.ItemName is not null)
            query = query.Where(x => x.Item.ItemModel!.Name.Contains(request.FilterModel.ItemName) ||
                                     x.Item.Brand!.Name.Contains(request.FilterModel.ItemName) ||
                                     x.Item.Group!.Name.Contains(request.FilterModel.ItemName));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.WarehouseName))
            query = query.Where(x => x.Warehouse != null && x.Warehouse.Name.Contains(request.FilterModel.WarehouseName));


        if (request.FilterModel.WriteOffReasonId is not null)
            query = query.Where(x => x.WriteOffReasonId == request.FilterModel.WriteOffReasonId);


        if (request.FilterModel.WriteOffStatusId is not null)
            query = query.Where(x => x.WriteOffStatusId == request.FilterModel.WriteOffStatusId);


        if (!string.IsNullOrWhiteSpace(request.FilterModel.WorkerName))
            query = query.Where(x => x.Worker != null && x.Worker.Name.Contains(request.FilterModel.WorkerName));
        
        if (request.FilterModel.WorkerId is not null)
            query = query.Where(x => x.WorkerId == request.FilterModel.WorkerId);

        
        if (request.FilterModel.id is not null)
            query = query.Where(x => x.Id == request.FilterModel.id);

        if (request.FilterModel.IsCanceled is not null)
            query = query.Where(entity => entity.IsCanceled == request.FilterModel.IsCanceled);

        query = query.OrderByDescending(x => x.Id)
            .ThenByDescending(x => x.DocDate)
            .Skip(request.FilterModel.PageSize * request.FilterModel.Skip)
            .Take(request.FilterModel.PageSize);

        return Task.FromResult(query.Select(x => new WriteOffGetDto
        {
            Id = x.Id,
            ItemId = x.ItemId,
            Code = x.Code,
            DocDate = x.DocDate,
            ItemCode = x.Item.Code,
            ItemGroupName = x.Item.Group != null ? x.Item.Group.Name : "",
            ItemBrand = x.Item.Brand != null ? x.Item.Brand.Name : "",
            Model = x.Item.ItemModel != null ? x.Item.ItemModel.Name : null,
            Quantity = x.Quantity,
            SerialNumber = x.SerialNumber,
            UnitPrice = x.UnitPrice,
            WarehouseId = x.WarehouseId,
            WarehouseName = x.Warehouse != null ? x.Warehouse.Name : null,
            BinLocationId = x.BinLocationId,
            BinLocationName = x.BinLocation != null ? x.BinLocation.Name : null,
            BinLocationCellId = x.BinLocationCellId,
            BinLocationCellName = x.BinLocationCell != null ? x.BinLocationCell.Name : null,
            WriteOffReasonId = x.WriteOffReasonId,
            WriteOffReasonName = x.WriteOffReason.Name,
            WriteOffStatusId = x.WriteOffStatusId,
            WriteOffStatusName = x.WriteOffStatus.Name,
            Description = x.Description,
            WorkerId = x.WorkerId,
            WorkerName = x.Worker != null ? x.Worker.Name : null,
            AssetKey = x.AssetKey,
            ClientId = x.ClientId,
            ClientName = x.Client != null ? x.Client.CardName : null,
            ClientAddress = x.Client != null ? x.Client.Address : null,
            ClientPhone = x.Client != null ? x.Client.PhoneNumber : null,
            SalesDate = x.SalesDate,
            CreatedById = x.CreatedById,
            CreatedByFirstName = x.CreatedBy.FirstName,
            CreatedByLastName = x.CreatedBy.LastName,
            CreatedByEmail = x.CreatedBy.Email,
            CreatedByPhoneNumber = x.CreatedBy.PhoneNumber,
            CreatedByUserName = x.CreatedBy.UserName,
        }).ToList());
    }
}