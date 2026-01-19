using Darian.Service.Application.DTOs;
using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.WriteOffs.Commands;

public class CreateWriteOffReasonCommand(WriteOffReasonCreateDto writeOffReasonCreateDto) : ICommand<bool>
{
    public WriteOffReasonCreateDto WriteOffReasonCreateDto { get; set; } = writeOffReasonCreateDto;
}