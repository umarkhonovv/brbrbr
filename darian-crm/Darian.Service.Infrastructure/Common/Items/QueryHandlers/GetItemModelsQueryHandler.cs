using AutoMapper;
using Darian.Service.Application.Common.Items.Queries;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Items.QueryHandlers;

public class GetItemModelsQueryHandler(IEntityRepositoryBase<ItemModel, ApplicationDbContext> repository, IMapper mapper)
    : IQueryHandler<GetItemModelsQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetItemModelsQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get(x => x.BrandId == request.BrandId);

        if (request.Name is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Name, $"%{request.Name}%"));

        var result = await query.ToListAsync(cancellationToken);
        return mapper.Map<List<CommonDto>>(result);
    }
}