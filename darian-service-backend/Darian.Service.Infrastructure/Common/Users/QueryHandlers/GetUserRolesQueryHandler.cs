using AutoMapper;
using Darian.Service.Application.Common.Users.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Users.QueryHandlers;

public class GetUserRolesQueryHandler(ApplicationDbContext application, IMapper mapper) : IQueryHandler<GetUserRolesQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
    {
        var query = application.UserRoles.Where(x => true);
        var result =  await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto>>(result);    }
}