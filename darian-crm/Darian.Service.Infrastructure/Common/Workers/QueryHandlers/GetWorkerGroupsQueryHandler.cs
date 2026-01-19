using AutoMapper;
using Darian.Service.Application.Common.Workers.Queries;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Workers;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Workers.QueryHandlers;

public class GetWorkerGroupsQueryHandler(IWorkerGroupsService workerGroupsService, IMapper mapper) : IQueryHandler<GetWorkerGroupsQuery, List<CommonDto?>>
{
    public async Task<List<CommonDto?>> Handle(GetWorkerGroupsQuery request, CancellationToken cancellationToken)
    {
        var query = workerGroupsService.Get();
        var result =  await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto?>>(result);
    }
}