using Darian.Service.Application.DTOs.Suppliers;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Suppliers.Commands;

public class CreateSupplierCommand(SupplierCreateDto dto) : ICommand<SupplierGetDto>
{
    public SupplierCreateDto Dto { get; set; } = dto;
}