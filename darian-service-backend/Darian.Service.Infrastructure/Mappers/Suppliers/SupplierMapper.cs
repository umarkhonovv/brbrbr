using AutoMapper;
using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Domain.Entities.Suppliers;

namespace Darian.Service.Infrastructure.Mappers.Suppliers;

internal class SupplierMapper : Profile
{
    public SupplierMapper()
    {
        CreateMap<SupplierCreateDto, Supplier>();
        CreateMap<SupplierUpdateDto, Supplier>();
        CreateMap<Supplier, SupplierGetDto>();
    }
}