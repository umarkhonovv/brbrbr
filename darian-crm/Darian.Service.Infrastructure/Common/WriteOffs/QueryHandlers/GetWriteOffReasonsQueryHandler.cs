using AutoMapper;
using Darian.Service.Application.Common.WriteOffs.Queries;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.WriteOffs.QueryHandlers;

public class GetWriteOffReasonsQueryHandler(IWriteOffReasonsService writeOffReasonsService, IMapper mapper)
    : IQueryHandler<GetWriteOffReasonsQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetWriteOffReasonsQuery request, CancellationToken cancellationToken)
    {
        var result = writeOffReasonsService.Get();
        return mapper.Map<List<CommonDto>>(await result.ToListAsync(cancellationToken));
    }
}