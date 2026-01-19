using AutoMapper;
using Darian.Service.Application.Common.Clients.Queries;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Clients.QueryHandlers;

public class GetClientGroupsQueryHandler(IClientGroupsService clientGroupsService, IMapper mapper)
    : IQueryHandler<GetClientGroupsQuery, List<CommonDto?>>
{
    public async Task<List<CommonDto?>> Handle(GetClientGroupsQuery request, CancellationToken cancellationToken)
    {
        var query = clientGroupsService.GetAsync(null);
        var result = await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto?>>(result);
    }
}