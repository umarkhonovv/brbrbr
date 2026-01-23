using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetInstallmentStatisticsByWorkerQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetInstallmentStatisticsByWorkerQuery, InstallmentStatisticsByWorkerGetDto>
{
    public async Task<InstallmentStatisticsByWorkerGetDto> Handle(GetInstallmentStatisticsByWorkerQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Users
            .Include(entity => entity.Worker)
            .Where(entity => entity.Installments.Count > 0);

        var countQuery = dbContext.Installments.AsQueryable();

        if (request.UserId is not null)
        {
            query = query.Where(entity => entity.Id == request.UserId);
            countQuery = countQuery.Where(entity => entity.UserId == request.UserId);
        }

        if (request.UserName is not null)
        {
            query = query.Where(entity => EF.Functions.ILike(entity.UserName, $"%{request.UserName}%"));
            countQuery = countQuery.Where(entity => EF.Functions.ILike(entity.User.UserName, $"%{request.UserName}%"));
        }

        if (request.WorkerId is not null)
        {
            query = query.Where(entity => entity.Worker.Id == request.WorkerId);
            countQuery = countQuery.Where(entity => entity.User.Worker.Id == request.WorkerId);
        }

        if (request.WorkerName is not null)
        {
            query = query.Where(entity => EF.Functions.ILike(entity.Worker.Name, $"%{request.WorkerName}%"));
            countQuery = countQuery.Where(entity => EF.Functions.ILike(entity.User.Worker.Name, $"%{request.WorkerName}%"));
        }

        if (request.WorkerCode is not null)
        {
            query = query.Where(entity => EF.Functions.ILike(entity.Worker.Code, $"%{request.WorkerCode}%"));
            countQuery = countQuery.Where(entity => EF.Functions.ILike(entity.User.Worker.Code, $"%{request.WorkerCode}%"));
        }

        if (request.WorkerId is not null)
        {
            query = query.Where(entity => entity.Worker.BranchId == request.BranchId);
            countQuery = countQuery.Where(entity => entity.User.Worker.BranchId == request.BranchId);
        }

        if (request.WorkerName is not null)
        {
            query = query.Where(entity => EF.Functions.ILike(entity.Worker.Branch.Name, $"%{request.BranchName}%"));
            countQuery = countQuery.Where(entity => EF.Functions.ILike(entity.User.Worker.Branch.Name, $"%{request.BranchName}%"));
        }

        if (request.FromInstallationDate is not null)
        {
            query = query.Where(entity => entity.Installments.Any(entity => entity.InstallationDate >= request.FromInstallationDate));
            countQuery = countQuery.Where(entity => entity.InstallationDate >= request.FromInstallationDate);
        }

        if (request.ToInstallationDate is not null)
        {
            query = query.Where(entity => entity.Installments.Any(entity => entity.InstallationDate <= request.ToInstallationDate));
            countQuery = countQuery.Where(entity => entity.InstallationDate <= request.ToInstallationDate);
        }

        if (request.FromWarrantyDate is not null)
        {
            query = query.Where(entity => entity.Installments.Any(entity => entity.WarrantyDate >= request.FromWarrantyDate));
            countQuery = countQuery.Where(entity => entity.WarrantyDate >= request.FromWarrantyDate);
        }

        if (request.ToWarrantyDate is not null)
        {
            query = query.Where(entity => entity.Installments.Any(entity => entity.WarrantyDate <= request.ToWarrantyDate));
            countQuery = countQuery.Where(entity => entity.InstallationDate <= request.ToWarrantyDate);
        }

        if (request.FromSalesDate is not null)
        {
            query = query.Where(entity => entity.Installments.Any(entity => entity.SalesDate >= request.FromSalesDate));
            countQuery = countQuery.Where(entity => entity.SalesDate >= request.FromSalesDate);
        }

        if (request.ToSalesDate is not null)
        {
            query = query.Where(entity => entity.Installments.Any(entity => entity.SalesDate <= request.ToSalesDate));
            countQuery = countQuery.Where(entity => entity.SalesDate <= request.FromSalesDate);
        }

        var totalCount = await countQuery.CountAsync(cancellationToken);

        var lines = query
            .Select(entity => new InstallmentStatisticsByWorkerGetDtoLine
            {
                UserId = entity.Id,
                UserFirstName = entity.FirstName,
                UserLastName = entity.LastName,
                UserPhoneNumber = entity.PhoneNumber,
                UserEmail = entity.Email,
                UserRoleId = entity.RoleId,
                UserRole = entity.Role.Name,
                //WorkerId = entity.Worker.Id,
                //WorkerName = entity.Worker.Name,
                //WorkerCode = entity.Worker.Code,
                //WorkerPhoneNumber = entity.Worker.PhoneNumber,
                //WorkerBranchId = entity.Worker.BranchId,
                //WorkerBranch = entity.Worker.Branch.Name,
                //WorkerGroupId = entity.Worker.GroupId,
                //WorkerGroup = entity.Worker.Group.Name,
                //WorkerRegion = entity.Worker.Region,
                InstallmentCount = entity.Installments.Count,
            });


        lines = lines.ApplyFilter(request);

        return new () { TotalCount = totalCount, Lines = await lines.ToListAsync(cancellationToken) };
    }
}
