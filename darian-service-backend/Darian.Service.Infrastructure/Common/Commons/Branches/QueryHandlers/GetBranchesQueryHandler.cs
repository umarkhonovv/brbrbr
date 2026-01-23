using AutoMapper;
using Darian.Service.Application.Common.Commons.Branches.Queries;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Branches.QueryHandlers;

public class GetBranchesQueryHandler(IBranchesService branchesService, IMapper mapper) : IQueryHandler<GetBranchesQuery, BranchGetDto>
{
    public async Task<BranchGetDto> Handle(GetBranchesQuery request, CancellationToken cancellationToken)
    {
        var query = branchesService.GetAsync(null);

        var count = query.Count();

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Keyword))
        {
            var keyword = request.FilterModel.Keyword;
            query = query.Where(c =>
                c!.Name.ToLower().Contains(keyword.ToLower()) ||
                c.Address.ToLower().Contains(keyword.ToLower()) ||
                c.Code.ToLower().Contains(keyword.ToLower()));
        }

        if (request.FilterModel.RegionId != 0)
            query = query.Where(c => c!.RegionId == request.FilterModel.RegionId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Name))
            query = query.Where(c => c!.Name.ToLower().Contains(request.FilterModel.Name.ToLower()));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Code))
            query = query.Where(c => c!.Code.ToLower().Contains(request.FilterModel.Code.ToLower()));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Address))
            query = query.Where(c => c!.Address.ToLower().Contains(request.FilterModel.Address.ToLower()));


        // Apply ordering and pagination

        query = query
            .OrderByDescending(c => c.Id)
            .Skip(request.FilterModel.PageSize * request.FilterModel.Skip)
            .Take(request.FilterModel.PageSize);

        var branches = await query.ToListAsync(cancellationToken);
        var lines = mapper.Map<List<BranchLines>>(branches);

        return new BranchGetDto
        {
            Count = count,
            Branches = lines
        };
    }
}