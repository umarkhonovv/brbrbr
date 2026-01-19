using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Suppliers.Queries;

public class GetSuppliersQuery(SupplierFilterModel filter) : IQuery<List<SupplierGetDto>>
{
    public SupplierFilterModel Filter { get; set; } = filter;
}