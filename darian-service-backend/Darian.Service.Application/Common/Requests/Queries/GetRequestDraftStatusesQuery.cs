using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Requests.Queries;

public class GetRequestDraftStatusesQuery : IQuery<List<CommonDto>>
{
    public int? Id { get; set; }
    
    public string? Name { get; set; }
}
