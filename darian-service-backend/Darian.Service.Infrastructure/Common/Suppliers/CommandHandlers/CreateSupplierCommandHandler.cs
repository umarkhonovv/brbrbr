using AutoMapper;
using Darian.Service.Application.Common.Suppliers.Commands;
using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Suppliers;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Suppliers.CommandHandlers;

internal class CreateSupplierCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<CreateSupplierCommand, SupplierGetDto>
{
    public async Task<SupplierGetDto> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = mapper.Map<Supplier>(request.Dto);
        var query = dbContext.Suppliers.AsQueryable();
        var existSupplier = await query.FirstOrDefaultAsync(entity => entity.Name == request.Dto.Name);

        if (existSupplier is not null)
            throw new InvalidOperationException($"Supplier with NAME {existSupplier.Name} is already exists with ID '{existSupplier.Id}'.");

        await dbContext.AddAsync(supplier);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<SupplierGetDto>(supplier);
    }
}