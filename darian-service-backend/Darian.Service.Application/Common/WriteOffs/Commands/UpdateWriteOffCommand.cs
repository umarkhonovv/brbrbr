using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.WriteOffs.Commands;

public class UpdateWriteOffCommand(WriteOffUpdateDto writeOffUpdateDto) : ICommand<bool>
{
    public WriteOffUpdateDto WriteOffUpdateDto { get; set; } = writeOffUpdateDto;
}