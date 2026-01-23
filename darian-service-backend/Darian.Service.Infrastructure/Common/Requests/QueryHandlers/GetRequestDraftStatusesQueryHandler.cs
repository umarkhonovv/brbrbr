using AutoMapper;
using AutoMapper.QueryableExtensions;
using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.QueryHandlers;

internal class GetRequestDraftStatusesQueryHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetRequestDraftStatusesQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetRequestDraftStatusesQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.RequestDraftStatus.AsNoTracking();

        if (request.Id is not null)
            query = query.Where(entity => entity.Id == request.Id);

        if (request.Name is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Name, $"%{request.Name}%"));

        var data = query.ProjectTo<CommonDto>(mapper.ConfigurationProvider);

        return await data.ToListAsync(cancellationToken);
    }
}
