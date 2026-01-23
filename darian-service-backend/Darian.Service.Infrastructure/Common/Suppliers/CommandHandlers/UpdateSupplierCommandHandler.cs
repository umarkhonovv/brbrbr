using AutoMapper;
using Darian.Service.Application.Common.Suppliers.Commands;
using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Suppliers.CommandHandlers;

internal class UpdateSupplierCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateSupplierCommand, SupplierGetDto>
{
    public async Task<SupplierGetDto> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await dbContext.Suppliers.FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Supplier with ID '{request.Dto.Id}' is not found.");

        var unique = await dbContext.Suppliers.FirstOrDefaultAsync(entity => entity.Name == request.Dto.Name, cancellationToken);

        if (unique is not null && unique.Name != supplier.Name)
            throw new InvalidOperationException($"Supplier with NAME '{request.Dto.Name}' is already exist with ID '{unique.Id}'.");

        supplier.Name = request.Dto.Name;

        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<SupplierGetDto>(supplier);
    }
}