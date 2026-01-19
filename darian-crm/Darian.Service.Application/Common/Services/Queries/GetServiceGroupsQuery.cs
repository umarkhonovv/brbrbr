using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Services.Queries;

public class GetServiceGroupsQuery : IQuery<List<CommonDto?>>
{
    public string? Name { get; set; }
}