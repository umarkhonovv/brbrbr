using AutoMapper;
using Darian.Service.Application.Common.Services.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Services.QueryHandlers;

public class GetServiceGroupsQueryHandler(IEntityRepositoryBase<ServiceGroup, ApplicationDbContext> repository, IMapper mapper)
    : IQueryHandler<GetServiceGroupsQuery, List<CommonDto?>>
{
    public async Task<List<CommonDto?>> Handle(GetServiceGroupsQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get(entity => request.Name == null || EF.Functions.ILike(entity.Name, request.Name));
        var result = await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto?>>(result);
    }
}