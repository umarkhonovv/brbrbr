using AutoMapper;
using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.QueryHandlers;

public class GetRequestStatusesQueryHandler(IEntityRepositoryBase<RequestStatus, ApplicationDbContext> repository, IMapper mapper)
    : IQueryHandler<GetRequestStatusesQuery, List<CommonDto?>>
{
    public async Task<List<CommonDto?>> Handle(GetRequestStatusesQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get();
        var result = await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto?>>(result);
    }
}