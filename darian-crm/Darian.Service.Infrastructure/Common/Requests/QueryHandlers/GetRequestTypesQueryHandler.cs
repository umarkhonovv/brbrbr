using AutoMapper;
using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.QueryHandlers;

public class GetRequestTypesQueryHandler(IEntityRepositoryBase<RequestType, ApplicationDbContext> repository, IMapper mapper)
    : IQueryHandler<GetRequestTypesQuery, List<CommonDto?>>
{
    public async Task<List<CommonDto?>> Handle(GetRequestTypesQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get();
        var result = await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto?>>(result);
    }
}