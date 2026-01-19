using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Services.Commands;

public class CreateServiceGroupCommand : ICommand<CommonDto>
{
    public required string Name { get; set; }
}
