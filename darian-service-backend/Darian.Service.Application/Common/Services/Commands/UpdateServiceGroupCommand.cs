using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Services.Commands;

public class UpdateServiceGroupCommand : ICommand<CommonDto>
{
    public int Id { get; set; }
    public required string Name { get; set; }
}
