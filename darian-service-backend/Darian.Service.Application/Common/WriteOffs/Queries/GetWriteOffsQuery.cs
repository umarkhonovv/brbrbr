using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.WriteOffs.Queries;

public class GetWriteOffsQuery(WriteOffsFilterModel filterModel) : IQuery<List<WriteOffGetDto>>
{
    public WriteOffsFilterModel FilterModel { get; set; } = filterModel;
}