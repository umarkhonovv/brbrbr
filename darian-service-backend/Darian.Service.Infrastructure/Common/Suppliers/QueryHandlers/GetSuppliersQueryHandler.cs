using AutoMapper;
using Darian.Service.Application.Common.Suppliers.Queries;
using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Suppliers.QueryHandlers;

internal class GetSuppliersQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetSuppliersQuery, List<SupplierGetDto>>
{
    public async Task<List<SupplierGetDto>> Handle(GetSuppliersQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Suppliers.AsQueryable();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.Name is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Name, $"%{request.Filter.Name}%"));

        var suppliers = await query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize)
            .ToListAsync(cancellationToken);

        return mapper.Map<List<SupplierGetDto>>(suppliers);
    }
}