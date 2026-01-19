using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Commons.Branches.Commands;

public class UpdateBranchCommand(BranchUpdateDto branchUpdateDto) : ICommand<bool>
{
    public BranchUpdateDto BranchUpdateDto { get; set; } = branchUpdateDto;
}