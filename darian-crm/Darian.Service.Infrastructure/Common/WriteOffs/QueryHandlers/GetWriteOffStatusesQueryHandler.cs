using AutoMapper;
using Darian.Service.Application.Common.WriteOffs.Queries;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.WriteOffs.QueryHandlers;

public class GetWriteOffStatusesQueryHandler(IWriteOffStatusesService writeOffStatusesService, IMapper mapper)
    : IQueryHandler<GetWriteOffStatusesQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetWriteOffStatusesQuery request, CancellationToken cancellationToken)
    {
        var result = writeOffStatusesService.GetStatuses();
        return mapper.Map<List<CommonDto>>(await result.ToListAsync(cancellationToken));
    }
}