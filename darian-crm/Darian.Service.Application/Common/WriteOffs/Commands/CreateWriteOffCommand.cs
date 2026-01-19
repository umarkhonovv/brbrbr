using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Application.Common.WriteOffs.Commands;

public class CreateWriteOffCommand(WriteOffCreateDto writeOffCreateDto) : ICommand<WriteOff>
{
    public WriteOffCreateDto WriteOffCreateDto { get; set; } = writeOffCreateDto;
}