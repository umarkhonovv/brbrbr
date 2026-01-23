using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Specifications.Commands;

public class DeleteSpecificationCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}