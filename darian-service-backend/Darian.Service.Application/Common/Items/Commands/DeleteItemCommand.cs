using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Items.Commands;

public class DeleteItemCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}