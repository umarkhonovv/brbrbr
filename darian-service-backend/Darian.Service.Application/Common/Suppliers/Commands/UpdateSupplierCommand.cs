using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Suppliers.Commands;

public class UpdateSupplierCommand(SupplierUpdateDto dto) : ICommand<SupplierGetDto>
{
    public SupplierUpdateDto Dto { get; set; } = dto;
}