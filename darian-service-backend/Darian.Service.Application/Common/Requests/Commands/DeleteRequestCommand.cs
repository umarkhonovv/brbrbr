using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Requests.Commands;

public class DeleteRequestCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}