using Darian.Service.Application.DTOs.Usages;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Usages.Queries;

public class GetUsagesQuery(UsagesFilterModel filterModel) : IQuery<List<UsagesGetDto>>
{
    public UsagesFilterModel FilterModel { get; set; } = filterModel;
}