using AutoMapper;
using Darian.Service.Application.DTOs.PurchaseDocuments;
using Darian.Service.Domain.Entities.Purchases;

namespace Darian.Service.Infrastructure.Mappers;

public class PurchaseDocumentsMapper : Profile
{
    public PurchaseDocumentsMapper()
    {
        CreateMap<PurchaseDocument, PurchaseDocumentUpdateDto>().ReverseMap();
        CreateMap<PurchaseDocument, PurchaseDocumentCreateDto>().ReverseMap();
        
        
        //Lines

        CreateMap<PurchaseDocumentLine, PurchaseDocumentLinesCreateDto>().ReverseMap();
        CreateMap<PurchaseDocumentLine, PurchaseDocumentLinesUpdateDto>().ReverseMap();
    }
    
}