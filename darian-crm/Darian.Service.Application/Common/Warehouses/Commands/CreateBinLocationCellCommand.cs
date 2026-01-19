using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Application.Common.Warehouses.Commands;

public class CreateBinLocationCellCommand(BinLocationCellCreateDto binLocationCellCreateDto) : ICommand<BinLocationCell>
{
    public BinLocationCellCreateDto BinLocationCellCreateDto { get; set; } = binLocationCellCreateDto;
}