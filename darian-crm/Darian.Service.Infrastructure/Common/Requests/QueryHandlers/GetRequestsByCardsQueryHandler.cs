using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.QueryHandlers;

public class GetRequestsByCardsQueryHandler(ApplicationDbContext dbContext) : IQueryHandler<GetRequestsByCardQuery, List<RequestByCardDto>>
{
    public async Task<List<RequestByCardDto>> Handle(GetRequestsByCardQuery request, CancellationToken cancellationToken)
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

        // Apply ordering and pagination
        query = query
            .OrderByDescending(r => r.Id)
            .Skip(request.FilterModel.PageSize * request.FilterModel.Skip)
            .Take(request.FilterModel.PageSize);

        var requests = await query.Select(r => new RequestGetDto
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
            ServiceType = r.ServiceEntity.ServiceType.Name,
            Description = r.Description,
            BranchName = r.Branch.Name,
            BranchId = r.BranchId,
            WorkerId = r.WorkerId,
            WorkerName = r.Worker.Name,
            IsDelivery = r.IsDelivery,
            Assets = r.Assets,
            IsUrgent = r.IsUrgent,
            ItemName = r.Item.Group != null ? r.Item.Group.Name : r.ItemGroup,
            Brand =  r.Item.Brand != null ? r.Item.Brand.Name : r.ItemBrand,
            Model = r.Item.ItemModel != null ? r.Item.ItemModel.Name : r.ItemModel,
            SerialNumber = r.SerialNumber,
            SaleDate = r.SaleDate.ToString("dd.MM.yyyy"),
            CreatedByUser = r.CreatedByWho
        }).ToListAsync(cancellationToken);

        //Group by Statuses 
        
        var groupedRequests = requests
            .GroupBy(r => r.RequestStatus)
            .Select(g => new RequestByCardDto
            {
                Status = g.Key,
                Requests = g.ToList()
            })
            .ToList();
        
        return groupedRequests;
    }
}