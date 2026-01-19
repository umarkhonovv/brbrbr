using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Services.Commands;

public class DeleteServiceGroupCommand(int id) : ICommand
{
    public int Id { get; set; } = id;
}
