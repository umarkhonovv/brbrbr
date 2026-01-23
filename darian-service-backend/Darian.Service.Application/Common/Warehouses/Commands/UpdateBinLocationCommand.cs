using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Application.Common.Warehouses.Commands;

public class UpdateBinLocationCommand(BinLocationUpdateDto binLocationUpdateDto) : ICommand<BinLocationUpdateDto>
{
    public BinLocationUpdateDto BinLocationUpdateDto { get; set; } = binLocationUpdateDto;
}