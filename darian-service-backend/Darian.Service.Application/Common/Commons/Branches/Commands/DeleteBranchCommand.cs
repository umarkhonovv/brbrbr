using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Commons.Branches.Commands;

public class DeleteBranchCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}