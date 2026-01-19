using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Requests.Queries;

public class GetRequestCommentsQuery(RequestCommentFilter filter): IQuery<List<RequestCommentGetDto>>
{
    public RequestCommentFilter Filter { get; set; } = filter;
}
