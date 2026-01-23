using AutoMapper;
using Darian.Service.Application.Common.Items.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Items.QueryHandlers;

public class GetItemBrandsQueryHandler(IEntityRepositoryBase<ItemBrand, ApplicationDbContext> repository, IMapper mapper)  : IQueryHandler<GetItemBrandsQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetItemBrandsQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get();
        var result = await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto>>(result);
    }
}