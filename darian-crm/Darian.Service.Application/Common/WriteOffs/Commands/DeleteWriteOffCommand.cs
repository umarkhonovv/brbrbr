using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.WriteOffs.Commands;

public class DeleteWriteOffCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}