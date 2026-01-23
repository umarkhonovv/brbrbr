using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.QueryHandlers;

public class GetRequestsQueryHandler(ApplicationDbContext dbContext) : IQueryHandler<GetRequestsQuery, List<RequestGetDto>>
{
    public async Task<List<RequestGetDto>> Handle(GetRequestsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.ClientRequests.AsQueryable();

        if (request.FilterModel.Id != 0)
            query = query.Where(r => r.Id == request.FilterModel.Id);

        if (request.FilterModel.RequestTypeId != 0)
            query = query.Where(r => r.RequestTypeId == request.FilterModel.RequestTypeId);

        if (request.FilterModel.RequestStatusId != 0)
            query = query.Where(r => r.RequestStatusId == request.FilterModel.RequestStatusId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ClientName))
            query = query.Where(r =>
                r.Client.CardName.Contains(request.FilterModel.ClientName) || r.Client.PhoneNumber.Contains(request.FilterModel.ClientName));

        if (request.FilterModel.ServiceTypeId != 0)
            query = query.Where(r => r.ServiceEntity.ServiceTypeId == request.FilterModel.ServiceTypeId);

        if (request.FilterModel.BranchId != 0)
            query = query.Where(r => r.BranchId == request.FilterModel.BranchId);

        if (request.FilterModel.WorkerId != 0)
            query = query.Where(r => r.WorkerId == request.FilterModel.WorkerId);
        
        if (!string.IsNullOrWhiteSpace(request.FilterModel.BrandName))
            query = query.Where(r => r.Item.Brand != null && EF.Functions.ILike(r.Item.Brand.Name, $"%{request.FilterModel.BrandName}%"));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Model))
            query = query.Where(entity => entity.Item.ItemModel != null
                && entity.Item.ItemModel.Name.ToLower().Contains(request.FilterModel.Model.ToLower()));

        if (request.FilterModel.StartDate is not null)
            query = query.Where(entity => entity.DocDate >= request.FilterModel.StartDate);
        
        if (request.FilterModel.EndDate is not null)
            query = query.Where(entity => entity.DocDate <= request.FilterModel.EndDate);

        if (request.FilterModel.DocDate != default)
            query = query.Where(r => r.DocDate == request.FilterModel.DocDate);

        if (request.FilterModel.DueDate != default)
            query = query.Where(r => r.DueDate == request.FilterModel.DueDate);

        if (request.FilterModel.IsOverDue)
            query = query.Where(r => r.DueDate < DateOnly.FromDateTime(DateTime.Today));

        if (request.FilterModel.IsNew)
            query = query.Where(r => r.DocDate == DateOnly.FromDateTime(DateTime.Today));

        if (request.FilterModel.IsUrgent)
            query = query.Where(r => r.IsUrgent);

        if (request.FilterModel.BrandId is not null)
            query = query.Where(r => r.Item.BrandId == request.FilterModel.BrandId);

        if (request.FilterModel.GroupId is not null)
            query = query.Where(r => r.Item.GroupId == request.FilterModel.GroupId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Group))
            query = query.Where(r => r.Item.Group != null && EF.Functions.ILike(r.Item.Group.Name, $"%{request.FilterModel.Group}%"));

        if (request.FilterModel.WorkerId != 0)
            query = query.Where(r => r.WorkerId == request.FilterModel.WorkerId);

        if (request.FilterModel.IsCompleted is not null)
            query = request.FilterModel.IsCompleted.Value
                ? query.Where(r => r.RequestStatusId > 5)
                : query.Where(r => r.RequestStatusId <= 5);

        if (request.FilterModel.IsCanceled is not null)
            query = query.Where(entity => entity.IsCanceled == request.FilterModel.IsCanceled);

        if (request.FilterModel.TaskId is not null)
            query = query.Where(entity => entity.Tasks.Any(task => task.Id == request.FilterModel.TaskId));

        // Apply ordering and pagination
        query = query
            .OrderByDescending(r => r.CreatedTime)
            .Skip(request.FilterModel.PageSize * request.FilterModel.Skip)
            .Take(request.FilterModel.PageSize);

        return await query.Select(r => new RequestGetDto
        {
            Id = r.Id,
            DocDate = r.DocDate.ToString("dd.MM.yyyy"),
            DueDate = r.DueDate.ToString("dd.MM.yyyy"),
            RequestTypeId = r.RequestTypeId,
            RequestType = r.RequestType.Name,
            RequestStatusId = r.RequestStatusId,
            RequestStatus = r.RequestStatus.Name,
            ClientId = r.ClientId,
            ClientName = r.Client.CardName,
            ClientPhoneNumber = r.Client.PhoneNumber,
            ClientPhoneNumber1 = r.Client.PhoneNumber1,
            ClientPhoneNumber2 = r.Client.PhoneNumber2,
            ClientPhoneNumber3 = r.Client.PhoneNumber3,
            ClientAddress = r.Client.Address,
            Phone1 = r.Phone1,
            ServiceId = r.ServiceId,
            ServiceName = r.ServiceEntity.Name,
            ServiceCode = r.ServiceEntity.Code,
            ServicePrice = r.ServiceEntity.Price,
            ServiceTypeId = r.ServiceEntity.ServiceTypeId,
            ServiceType = r.ServiceEntity.ServiceType.Name,
            Description = r.Description,
            BranchName = r.Branch.Name,
            BranchId = r.BranchId,
            WorkerId = r.WorkerId,
            WorkerName = r.Worker.Name,
            IsDelivery = r.IsDelivery,
            Assets = r.Assets,
            InventoryTransferIds = r.InventoryTransfers.Select(it => it.Id).ToList(),
            IsUrgent = r.IsUrgent,
            ItemId = r.ItemId,
            ItemName = r.Item.Group != null ? r.Item.Group.Name : r.ItemGroup,
            Brand =  r.Item.Brand != null ? r.Item.Brand.Name : r.ItemBrand,
            BrandId = r.Item.BrandId,
            Group = r.Item.Group != null ? r.Item.Group.Name : r.ItemGroup,
            GroupId = r.Item.GroupId,
            Model = r.Item.ItemModel != null ? r.Item.ItemModel.Name : r.ItemModel,
            SerialNumber = r.SerialNumber,
            WorkerComment = r.WorkerComment,
            SaleDate = r.SaleDate.ToString("dd.MM.yyyy"),
            CreatedByUser = r.CreatedByWho,
            ServiceGroupId = r.ServiceEntity.ServiceGroupId,
            ServiceGroupName = r.ServiceEntity.ServiceGroup.Name,
            IsCompleted = r.RequestStatusId >= 5 ? true : false,
            ModifiedTime = r.ModifiedTime.Value.ToString("dd.MM.yyyy"),
            Comments = r.Comments.Select(entity => new RequestCommentGetDto
            {
                Id = entity.Id,
                Comment = entity.Comment,
                UserId = entity.UserId,
                FirstName = entity.User.FirstName,
                LastName = entity.User.LastName,
                RequestId = entity.ClientRequestId,
                PostTime = entity.PostTime.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH:mm:ss"),
                UserName = entity.User.UserName,
            })
            .OrderByDescending(entity => entity.Id)
            .ToList()
        }).ToListAsync(cancellationToken);
    }
}