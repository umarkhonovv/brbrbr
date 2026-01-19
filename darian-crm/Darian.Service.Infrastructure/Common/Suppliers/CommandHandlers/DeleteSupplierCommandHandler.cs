using Darian.Service.Application.Common.Suppliers.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Suppliers.CommandHandlers;

internal class DeleteSupplierCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<DeleteSupplierCommand>
{
    public async Task Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await dbContext.Suppliers
            .Include(entity => entity.PurchaseDocuments)
            .FirstOrDefaultAsync(entity => entity.Id == request.Id)
            ?? throw new InvalidOperationException($"Supplier with ID '{request.Id}' is not found.");

        if (supplier.PurchaseDocuments.Count > 0)
            throw new InvalidOperationException($"Supplier has some purchase. It cant be deleted.");

        dbContext.Remove(supplier);
        dbContext.SaveChanges();
    }
}