using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Services.Commands;

public class DeleteServiceCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}