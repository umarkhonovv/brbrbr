using AutoMapper;
using Darian.Service.Application.Common.Services.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Services.QueryHandlers;

public class GetServiceTypesQueryHandler(IEntityRepositoryBase<ServiceType, ApplicationDbContext> repository, IMapper mapper)
    : IQueryHandler<GetServiceTypesQuery, List<CommonDto?>>
{
    public async Task<List<CommonDto?>> Handle(GetServiceTypesQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get();
        var result = await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto?>>(result);
    }
}