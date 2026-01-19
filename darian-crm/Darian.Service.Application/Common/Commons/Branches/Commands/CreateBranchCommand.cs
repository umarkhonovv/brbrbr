using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Commons;

namespace Darian.Service.Application.Common.Commons.Branches.Commands;

public class CreateBranchCommand(BranchCreateDto branchCreateDto) : ICommand<Branch>
{
    public BranchCreateDto BranchCreateDto { get; set; } = branchCreateDto;
}