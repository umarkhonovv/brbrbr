using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Commons.Branches.Queries;

public class GetBranchesQuery(BranchesFilterModel filterModel) : IQuery<BranchGetDto>
{
    public BranchesFilterModel FilterModel { get; set; } = filterModel;
}