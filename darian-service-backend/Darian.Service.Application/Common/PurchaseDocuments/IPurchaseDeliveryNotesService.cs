using System.Linq.Expressions;
using Darian.Service.Application.DTOs.PurchaseDocuments;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Purchases;

namespace Darian.Service.Application.Common.PurchaseDocuments;

public interface IPurchaseDeliveryNotesService
{
    Task<List<PurchaseDocumentGetDto>> Get(PurchasesFilterModel filterModel, CancellationToken cancellationToken);
    
    Task<PurchaseDocument?> CreateAsync(PurchaseDocumentCreateDto purchaseDocumentCreateDto, CancellationToken cancellationToken = default);
    
    Task<PurchaseDocument?> UpdateAsync(PurchaseDocumentUpdateDto purchaseDocument, CancellationToken cancellationToken = default);
    
    Task<PurchaseDocument?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    
    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default);
}