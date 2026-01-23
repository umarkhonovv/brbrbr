using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Requests.Queries;

public class GetRequestDraftsQuery(RequestDraftFilter filter) : IQuery<List<RequestDraftGetDto>>
{
    public RequestDraftFilter Filter { get; set; } = filter;
}
